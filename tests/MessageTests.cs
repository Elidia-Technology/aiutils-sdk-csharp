using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AiUtils.Sdk;
using AiUtils.Sdk.Models;
using Xunit;

namespace AiUtils.Sdk.Tests;

/// <summary>
/// Tests for the Anthropic Messages resource (POST /v1/messages and
/// POST /v1/messages/stream). Reuses the <see cref="TestHandler"/> defined in
/// <see cref="AiUtilsClientTests"/>; no real network traffic is produced.
/// </summary>
public sealed class MessageTests
{
    private static (AiUtilsClient Client, TestHandler Handler) CreateClient()
    {
        var handler = new TestHandler();
        var httpClient = new HttpClient(handler);
        var client = new AiUtilsClient("test-api-key", new AiUtilsOptions
        {
            HttpClient = httpClient,
            BaseUrl = "http://localhost",
            MaxRetries = 0,
        });
        return (client, handler);
    }

    /// <summary>Converts a JSON literal written with single quotes into valid double-quoted JSON.</summary>
    private static string Json(string singleQuotedJson) => singleQuotedJson.Replace('\'', '"');

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }

    /// <summary>Builds an Anthropic-style SSE body with explicit <c>event:</c> lines.</summary>
    private static HttpResponseMessage AnthropicSseResponse(params (string Name, string Data)[] events)
    {
        var sb = new StringBuilder();
        foreach (var (name, data) in events)
        {
            sb.Append("event: ").Append(name).Append('\n');
            sb.Append("data: ").Append(data).Append("\n\n");
        }
        sb.Append("data: [DONE]\n\n");

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(sb.ToString(), Encoding.UTF8, "text/event-stream"),
        };
    }

    // ---------------------------------------------------------------------
    // Client wiring
    // ---------------------------------------------------------------------

    [Fact]
    public void Client_MessagesProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Messages);
    }

    // ---------------------------------------------------------------------
    // Create (non-stream)
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Messages_CreateAsync_ReturnsParsedMessage()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'msg_001','type':'message','role':'assistant','model':'claude-haiku-4-5'," +
            "'content':[{'type':'text','text':'Hi there'}],'stop_reason':'end_turn','stop_sequence':null," +
            "'usage':{'input_tokens':3,'output_tokens':2}}"));

        var request = new MessageRequest
        {
            Model = "claude-haiku-4-5",
            MaxTokens = 256,
            Messages = new List<MessageParam> { new() { Role = "user", Content = "Hi" } },
        };

        var message = await client.Messages.CreateAsync(request);

        Assert.Equal("msg_001", message.Id);
        Assert.Equal("message", message.Type);
        Assert.Equal("assistant", message.Role);
        Assert.Equal("claude-haiku-4-5", message.Model);
        Assert.Single(message.Content);
        Assert.Equal("text", message.Content[0].Type);
        Assert.Equal("Hi there", message.Content[0].Text);
        Assert.Equal("end_turn", message.StopReason);
        Assert.Null(message.StopSequence);
        Assert.Equal(3, message.Usage.InputTokens);
        Assert.Equal(2, message.Usage.OutputTokens);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/messages", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"max_tokens\":256", handler.LastRequestBody);
        Assert.Contains("\"model\":\"claude-haiku-4-5\"", handler.LastRequestBody);
        Assert.Contains("\"role\":\"user\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Messages_CreateAsync_SerializesContentBlocksAndOmitsAbsentOptionals()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'msg_002','type':'message','role':'assistant','model':'m'," +
            "'content':[{'type':'text','text':'ok'}],'stop_reason':'end_turn'," +
            "'usage':{'input_tokens':1,'output_tokens':1}}"));

        var request = new MessageRequest
        {
            Model = "m",
            MaxTokens = 64,
            Messages = new List<MessageParam>
            {
                new()
                {
                    Role = "user",
                    Content = new List<MessageContentBlock> { new() { Type = "text", Text = "Hello" } },
                },
            },
        };

        await client.Messages.CreateAsync(request);

        Assert.Contains("\"content\":[{\"type\":\"text\",\"text\":\"Hello\"}]", handler.LastRequestBody);
        // Absent optional fields are not serialized (JsonIgnoreCondition.WhenWritingNull).
        foreach (var absent in new[] { "system", "temperature", "top_p", "top_k", "stop_sequences" })
        {
            Assert.DoesNotContain("\"" + absent + "\":", handler.LastRequestBody);
        }
    }

    // ---------------------------------------------------------------------
    // Stream (SSE)
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Messages_StreamAsync_YieldsAnthropicEventSequence()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => AnthropicSseResponse(
            ("message_start", Json("{'type':'message_start','message':{'id':'msg_s','type':'message','role':'assistant','content':[],'model':'m','stop_reason':null,'usage':{'input_tokens':0,'output_tokens':0}}}")),
            ("content_block_start", Json("{'type':'content_block_start','index':0,'content_block':{'type':'text','text':''}}")),
            ("content_block_delta", Json("{'type':'content_block_delta','index':0,'delta':{'type':'text_delta','text':'Hello'}}")),
            ("content_block_delta", Json("{'type':'content_block_delta','index':0,'delta':{'type':'text_delta','text':' world'}}")),
            ("content_block_stop", Json("{'type':'content_block_stop','index':0}")),
            ("message_delta", Json("{'type':'message_delta','delta':{'stop_reason':'end_turn','stop_sequence':null},'usage':{'output_tokens':2}}")),
            ("message_stop", Json("{'type':'message_stop'}")));

        var request = new MessageRequest
        {
            Model = "m",
            MaxTokens = 256,
            Messages = new List<MessageParam> { new() { Role = "user", Content = "Hi" } },
        };

        var events = new List<MessageStreamEvent>();
        await foreach (var evt in client.Messages.StreamAsync(request))
        {
            events.Add(evt);
        }

        Assert.Equal("/v1/messages/stream", handler.LastRequest!.RequestUri!.AbsolutePath);
        Assert.Contains("\"stream\":true", handler.LastRequestBody);

        var names = events.ConvertAll(e => e.Event);
        Assert.Equal(7, names.Count);
        Assert.Equal("message_start", names[0]);
        Assert.Equal("content_block_start", names[1]);
        Assert.Equal("content_block_delta", names[2]);
        Assert.Equal("content_block_delta", names[3]);
        Assert.Equal("content_block_stop", names[4]);
        Assert.Equal("message_delta", names[5]);
        Assert.Equal("message_stop", names[6]);

        var delta1 = (Dictionary<string, object?>)events[2].Data["delta"]!;
        var delta2 = (Dictionary<string, object?>)events[3].Data["delta"]!;
        Assert.Equal("Hello", delta1["text"]);
        Assert.Equal(" world", delta2["text"]);

        var stopReason = ((Dictionary<string, object?>)events[5].Data["delta"]!)["stop_reason"];
        Assert.Equal("end_turn", stopReason);
    }
}

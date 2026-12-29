using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AiUtils.Sdk;
using AiUtils.Sdk.Exceptions;
using AiUtils.Sdk.Models;
using Xunit;

namespace AiUtils.Sdk.Tests;

/// <summary>
/// A message handler that lets each test register a synchronous response factory.
/// Used as the terminal handler for the <see cref="HttpClient"/> injected into
/// <see cref="AiUtilsOptions.HttpClient"/> so no real network traffic is produced.
/// </summary>
public sealed class TestHandler : DelegatingHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage>? Handler { get; set; }

    public HttpRequestMessage? LastRequest { get; private set; }

    public string? LastRequestBody { get; private set; }

    public int CallCount { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        CallCount++;
        LastRequest = request;
        LastRequestBody = request.Content != null
            ? await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false)
            : null;

        if (Handler == null)
        {
            throw new InvalidOperationException("TestHandler.Handler was not configured for this test.");
        }

        return Handler(request);
    }
}

public sealed class AiUtilsClientTests
{
    // ---------------------------------------------------------------------
    // Test helpers
    // ---------------------------------------------------------------------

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

    private static HttpResponseMessage ErrorResponse(HttpStatusCode status, string message)
    {
        return JsonResponse(status, Json($"{{'error':{{'message':'{message}'}}}}"));
    }

    private static HttpResponseMessage SseResponse(params string[] dataLines)
    {
        var sb = new StringBuilder();
        foreach (var line in dataLines)
        {
            sb.Append("data: ").Append(line).Append("\n\n");
        }
        sb.Append("data: [DONE]\n\n");

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(sb.ToString(), Encoding.UTF8, "text/event-stream"),
        };
    }

    // ---------------------------------------------------------------------
    // Client construction
    // ---------------------------------------------------------------------

    [Fact]
    public void Constructor_DefaultOptions_CreatesClientSuccessfully()
    {
        using var client = new AiUtilsClient("test-key");
        Assert.NotNull(client);
    }

    [Fact]
    public void Constructor_EmptyApiKey_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new AiUtilsClient(""));
    }

    [Fact]
    public void Constructor_WhitespaceApiKey_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new AiUtilsClient("   "));
    }

    [Fact]
    public void Constructor_NullApiKey_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new AiUtilsClient(null!));
    }

    [Fact]
    public async Task Constructor_CustomOptions_UsesConfiguredBaseUrlAndTrimsTrailingSlash()
    {
        var handler = new TestHandler();
        var httpClient = new HttpClient(handler);
        using var client = new AiUtilsClient("test-api-key", new AiUtilsOptions
        {
            HttpClient = httpClient,
            BaseUrl = "http://example.local:9999/",
            MaxRetries = 0,
        });
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'balance_dt':1}"));

        await client.Wallet.BalanceAsync();

        Assert.Equal("http://example.local:9999/v1/wallet/balance", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public void Client_ChatProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Chat);
    }

    [Fact]
    public void Client_ImagesProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Images);
    }

    [Fact]
    public void Client_EmbeddingsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Embeddings);
    }

    [Fact]
    public void Client_GenerationsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Generations);
    }

    [Fact]
    public void Client_ModelsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Models);
    }

    [Fact]
    public void Client_WalletProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Wallet);
    }

    [Fact]
    public void Client_BillingProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Billing);
    }

    [Fact]
    public void Client_WebhooksProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Webhooks);
    }

    [Fact]
    public void Client_FilesProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Files);
    }

    [Fact]
    public void Client_ToolsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Tools);
    }

    [Fact]
    public void Client_AudioProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Audio);
    }

    [Fact]
    public void Client_BatchProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Batch);
    }

    [Fact]
    public void Client_TeamsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Teams);
    }

    [Fact]
    public void Client_UsageProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Usage);
    }

    [Fact]
    public void Client_ReferralsProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Referrals);
    }

    [Fact]
    public void Client_AccountProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Account);
    }

    [Fact]
    public void Client_VaultProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Vault);
    }

    [Fact]
    public void Client_RagProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Rag);
    }

    // ---------------------------------------------------------------------
    // Chat completions
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Chat_CreateAsync_ReturnsParsedResponse()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'chatcmpl-1','object':'chat.completion','created':1700000000,'model':'gpt-test'," +
            "'provider':'openai','usage':{'prompt_tokens':10,'completion_tokens':5,'total_tokens':15,'dt_consumed':1.5}," +
            "'choices':[{'index':0,'message':{'role':'assistant','content':'Hello there'},'finish_reason':'stop'}]}"));

        var request = new ChatRequest
        {
            Model = "gpt-test",
            Messages = new List<ChatMessage> { new() { Role = "user", Content = "Hi" } },
        };

        var response = await client.Chat.CreateAsync(request);

        Assert.Equal("chatcmpl-1", response.Id);
        Assert.Equal("openai", response.Provider);
        Assert.Single(response.Choices);
        Assert.Equal("Hello there", response.Choices[0].Message.Content);
        Assert.Equal(15, response.Usage.TotalTokens);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/chat/completions", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Chat_StreamAsync_YieldsChunksAndStopsAtDone()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => SseResponse(
            Json("{'id':'c1','object':'chat.completion.chunk','created':1,'model':'gpt-test'," +
                 "'choices':[{'index':0,'delta':{'role':'assistant','content':'Hel'},'finish_reason':null}]}"),
            Json("{'id':'c1','object':'chat.completion.chunk','created':1,'model':'gpt-test'," +
                 "'choices':[{'index':0,'delta':{'content':'lo'},'finish_reason':'stop'}]}"));

        var request = new ChatRequest
        {
            Model = "gpt-test",
            Messages = new List<ChatMessage> { new() { Role = "user", Content = "Hi" } },
        };

        var chunks = new List<ChatStreamChunk>();
        await foreach (var chunk in client.Chat.StreamAsync(request))
        {
            chunks.Add(chunk);
        }

        Assert.Equal(2, chunks.Count);
        Assert.Equal("Hel", chunks[0].Choices[0].Delta.Content);
        Assert.Equal("lo", chunks[1].Choices[0].Delta.Content);
        Assert.Equal("stop", chunks[1].Choices[0].FinishReason);
        Assert.Equal("/v1/chat/completions/stream", handler.LastRequest!.RequestUri!.AbsolutePath);
        Assert.Contains("\"stream\":true", handler.LastRequestBody);
    }

    [Fact]
    public async Task Chat_CreateAsync_WithResponseFormat_SerializesItIntoBody()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'chatcmpl-2','object':'chat.completion','created':1700000000,'model':'gpt-test'," +
            "'choices':[{'index':0,'message':{'role':'assistant','content':'ok'},'finish_reason':'stop'}]}"));

        var request = new ChatRequest
        {
            Model = "gpt-test",
            Messages = new List<ChatMessage> { new() { Role = "user", Content = "Hi" } },
            ResponseFormat = new Dictionary<string, object?> { ["type"] = "json_object" },
        };

        var response = await client.Chat.CreateAsync(request);

        Assert.Equal("chatcmpl-2", response.Id);
        Assert.Contains("\"response_format\":{\"type\":\"json_object\"}", handler.LastRequestBody);
    }

    [Fact]
    public async Task Chat_CreateAsync_WithStreamTrue_ThrowsAndNeverSendsRequest()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'chatcmpl-x','object':'chat.completion','created':1700000000,'model':'gpt-test'," +
            "'choices':[{'index':0,'message':{'role':'assistant','content':'nope'},'finish_reason':'stop'}]}"));

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => client.Chat.CreateAsync(new ChatRequest
        {
            Model = "m",
            Messages = new List<ChatMessage>(),
            Stream = true,
        }));

        Assert.Contains("StreamAsync", ex.Message);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task Chat_CreateAsync_StreamFalseOrDefault_StillSendsAndParses()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'chatcmpl-3','object':'chat.completion','created':1700000000,'model':'gpt-test'," +
            "'choices':[{'index':0,'message':{'role':'assistant','content':'ok'},'finish_reason':'stop'}]}"));

        var request = new ChatRequest
        {
            Model = "gpt-test",
            Messages = new List<ChatMessage> { new() { Role = "user", Content = "Hi" } },
        };

        var defaultStream = await client.Chat.CreateAsync(request);
        Assert.Equal("chatcmpl-3", defaultStream.Id);

        request.Stream = false;
        var explicitFalse = await client.Chat.CreateAsync(request);
        Assert.Equal("chatcmpl-3", explicitFalse.Id);

        Assert.Equal(2, handler.CallCount);
    }

    // ---------------------------------------------------------------------
    // Images
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Images_GenerateAsync_ReturnsResponse()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'created':1700000000,'data':[{'url':'https://example.com/img1.png'}]}"));

        var response = await client.Images.GenerateAsync(new ImageRequest
        {
            Model = "dall-e",
            Prompt = "a cat",
            N = 1,
            Size = "512x512",
        });

        Assert.Single(response.Data);
        Assert.Equal("https://example.com/img1.png", response.Data[0].Url);
        Assert.Equal("/v1/images/generations", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Embeddings
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Embeddings_CreateAsync_ReturnsResponse()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'object':'list','data':[{'object':'embedding','index':0,'embedding':[0.1,0.2,0.3]}]," +
            "'model':'embed-1','usage':{'prompt_tokens':3,'total_tokens':3}}"));

        var response = await client.Embeddings.CreateAsync(new EmbeddingRequest { Model = "embed-1", Input = "hello world" });

        Assert.Single(response.Data);
        Assert.Equal(3, response.Data[0].Embedding.Count);
        Assert.Equal(3, response.Usage.TotalTokens);
        Assert.Equal("/v1/embeddings", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Embeddings_CreateAsync_SupportsArrayInput()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'data':[{'index':0,'embedding':[0.1]},{'index':1,'embedding':[0.2]}],'usage':{'prompt_tokens':2,'total_tokens':2}}"));

        var response = await client.Embeddings.CreateAsync(new EmbeddingRequest { Input = new[] { "a", "b" } });

        Assert.Equal(2, response.Data.Count);
        Assert.Contains("\"a\"", handler.LastRequestBody);
        Assert.Contains("\"b\"", handler.LastRequestBody);
    }

    // ---------------------------------------------------------------------
    // Generations
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Generations_CreateAsync_ReturnsImmediatelyWhenNotWaiting()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_1','status':'processing','model':'video-model','created_at':'2026-12-27T00:00:00Z'}"));

        var response = await client.Generations.CreateAsync(new GenerationRequest
        {
            Model = "video-model",
            Parameters = new Dictionary<string, object?> { ["duration"] = 5 },
        });

        Assert.Equal("gen_1", response.Id);
        Assert.Equal("processing", response.Status);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Generations_CreateAsync_SetsDefaultTimeoutInRequestBody()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_2','status':'completed','created_at':'2026-12-27T00:00:00Z'}"));

        await client.Generations.CreateAsync(new GenerationRequest { Model = "m" });

        Assert.Contains("\"timeout\":300", handler.LastRequestBody);
    }

    [Fact]
    public async Task Generations_CreateAsync_WaitForCompletion_PollsUntilDone()
    {
        var (client, handler) = CreateClient();
        var callCount = 0;
        handler.Handler = req =>
        {
            callCount++;
            return callCount == 1
                ? JsonResponse(HttpStatusCode.OK, Json("{'id':'gen_3','status':'processing','created_at':'2026-12-27T00:00:00Z'}"))
                : JsonResponse(HttpStatusCode.OK, Json("{'id':'gen_3','status':'completed','created_at':'2026-12-27T00:00:00Z','output':{'url':'x'}}"));
        };

        var response = await client.Generations.CreateAsync(new GenerationRequest
        {
            Model = "m",
            WaitForCompletion = true,
            Timeout = 10,
        });

        Assert.Equal("completed", response.Status);
        Assert.True(callCount >= 2);
    }

    [Fact]
    public async Task Generations_GetAsync_ReturnsCurrentState()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_4','status':'completed','created_at':'2026-12-27T00:00:00Z','download_urls':['https://x/1.mp4']}"));

        var response = await client.Generations.GetAsync("gen_4");

        Assert.Equal("completed", response.Status);
        Assert.Equal("/v1/generations/gen_4", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Generations_StreamAsync_YieldsProgressEvents()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => SseResponse(
            Json("{'progress':10}"),
            Json("{'progress':100,'status':'completed'}"));

        var events = new List<Dictionary<string, object?>>();
        await foreach (var evt in client.Generations.StreamAsync("gen_5"))
        {
            events.Add(evt);
        }

        Assert.Equal(2, events.Count);
        Assert.Equal((long)100, events[1]["progress"]);
        Assert.Equal("/v1/generations/gen_5/stream", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    /// <summary>
    /// The full E4-T1 / AIUT-4392 wire record must parse into every typed field:
    /// progress, step, the <see cref="GenerationError"/> OBJECT (not a bare string),
    /// dt_reserved, dt_consumed null, and ISO-8601 created_at/completed_at strings
    /// (never numeric epochs).
    /// </summary>
    [Fact]
    public async Task Generations_GetAsync_ParsesFullWireRecord()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_10','status':'completed','model':'video-model','progress':100,'step':'completed'," +
            "'output':{'url':'https://cdn.aiutils.io/video.mp4'},'download_urls':['https://cdn.aiutils.io/video.mp4']," +
            "'dt_reserved':50,'dt_consumed':20,'error':null,'webhook_url':'https://example.com/hook'," +
            "'created_at':'2026-12-27T00:00:00Z','completed_at':'2026-12-27T00:01:00Z'}"));

        var response = await client.Generations.GetAsync("gen_10");

        Assert.Equal("gen_10", response.Id);
        Assert.Equal("completed", response.Status);
        Assert.Equal("video-model", response.Model);
        Assert.Equal(100, response.Progress);
        Assert.Equal("completed", response.Step);
        Assert.NotNull(response.Output);
        Assert.Equal("https://cdn.aiutils.io/video.mp4", response.Output!["url"]);
        Assert.Single(response.DownloadUrls!);
        Assert.Equal("https://cdn.aiutils.io/video.mp4", response.DownloadUrls![0]);
        Assert.Equal(50.0, response.DtReserved!.Value);
        Assert.Equal(20.0, response.DtConsumed!.Value);
        Assert.Null(response.Error);
        Assert.Equal("https://example.com/hook", response.WebhookUrl);
        Assert.Equal("2026-12-27T00:00:00Z", response.CreatedAt);
        Assert.Equal("2026-12-27T00:01:00Z", response.CompletedAt);
    }

    /// <summary>
    /// A failed record keeps its last measured progress (42), carries the
    /// {code, message} error OBJECT, and reports dt_consumed 0 (reserve refunded).
    /// The error must never surface as a bare string.
    /// </summary>
    [Fact]
    public async Task Generations_GetAsync_FailedRecord_KeepsProgressAndExposesErrorObject()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_11','status':'failed','model':'video-model','progress':42,'step':'failed'," +
            "'output':null,'dt_reserved':50,'dt_consumed':0," +
            "'error':{'code':'provider_error','message':'upstream timed out'}," +
            "'created_at':'2026-12-27T00:00:00Z','completed_at':'2026-12-27T00:00:42Z'}"));

        var response = await client.Generations.GetAsync("gen_11");

        Assert.Equal("failed", response.Status);
        Assert.Equal(42, response.Progress); // last measured value KEPT on failure
        Assert.Equal("failed", response.Step);
        Assert.NotNull(response.Error);
        Assert.Equal("provider_error", response.Error!.Code);
        Assert.Equal("upstream timed out", response.Error!.Message);
        Assert.Equal(50.0, response.DtReserved!.Value);
        Assert.Equal(0.0, response.DtConsumed!.Value); // refunded
        Assert.Equal("2026-12-27T00:00:00Z", response.CreatedAt);
        Assert.Equal("2026-12-27T00:00:42Z", response.CompletedAt);
    }

    /// <summary>
    /// An async submit (wait_for_completion=false) returns immediately without
    /// polling: status "queued", dt_reserved set, dt_consumed null, progress 0,
    /// step "queued", and an id the client can poll.
    /// </summary>
    [Fact]
    public async Task Generations_CreateAsync_ReturnsQueuedWithoutWaiting()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'gen_12','status':'queued','model':'video-model','progress':0,'step':'queued'," +
            "'dt_reserved':50,'dt_consumed':null,'created_at':'2026-12-27T00:00:00Z'}"));

        var response = await client.Generations.CreateAsync(new GenerationRequest
        {
            Model = "video-model",
            Parameters = new Dictionary<string, object?> { ["duration"] = 5 },
            WaitForCompletion = false,
        });

        Assert.Equal("gen_12", response.Id);
        Assert.Equal("queued", response.Status);
        Assert.Equal(0, response.Progress);
        Assert.Equal("queued", response.Step);
        Assert.Equal(50.0, response.DtReserved!.Value);
        Assert.Null(response.DtConsumed); // null until settled
        Assert.Equal("2026-12-27T00:00:00Z", response.CreatedAt);
        Assert.Equal(1, handler.CallCount); // no poll loop entered
    }

    /// <summary>
    /// The poll loop must stop on EVERY terminal status ("completed", "failed",
    /// "timeout", "cancelled") once a poll returns it.
    /// </summary>
    [Theory]
    [InlineData("completed")]
    [InlineData("failed")]
    [InlineData("timeout")]
    [InlineData("cancelled")]
    public async Task Generations_CreateAsync_WaitForCompletion_StopsOnEveryTerminalStatus(string terminalStatus)
    {
        var (client, handler) = CreateClient();
        var callCount = 0;
        handler.Handler = req =>
        {
            callCount++;
            return callCount == 1
                ? JsonResponse(HttpStatusCode.OK, Json($"{{'id':'gen_13','status':'queued','created_at':'2026-12-27T00:00:00Z'}}"))
                : JsonResponse(HttpStatusCode.OK, Json($"{{'id':'gen_13','status':'{terminalStatus}','created_at':'2026-12-27T00:00:00Z'}}"));
        };

        var response = await client.Generations.CreateAsync(new GenerationRequest
        {
            Model = "m",
            WaitForCompletion = true,
            Timeout = 30,
        });

        Assert.Equal(terminalStatus, response.Status);
        Assert.True(callCount >= 2); // entered the poll loop and broke on the terminal status
    }

    /// <summary>
    /// The poll loop keeps waiting on every in-flight alias — "queued", "running"
    /// and the legacy "processing" — and only stops once a terminal status appears.
    /// </summary>
    [Fact]
    public async Task Generations_CreateAsync_WaitForCompletion_KeepsWaitingOnAllInflightAliases()
    {
        var (client, handler) = CreateClient();
        var statuses = new Queue<string>(new[] { "queued", "running", "processing", "completed" });
        handler.Handler = _ =>
        {
            var status = statuses.Dequeue();
            return JsonResponse(HttpStatusCode.OK, Json(
                $"{{'id':'gen_14','status':'{status}','created_at':'2026-12-27T00:00:00Z'}}"));
        };

        var response = await client.Generations.CreateAsync(new GenerationRequest
        {
            Model = "m",
            WaitForCompletion = true,
            Timeout = 30,
        });

        Assert.Equal("completed", response.Status);
        Assert.Equal(4, handler.CallCount); // polled through queued -> running -> processing -> completed
    }

    // ---------------------------------------------------------------------
    // Models
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Models_ListAsync_NoFilters_ReturnsList()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'models':[{'id':'m1','vendor':'openai','pricing':{'free':false}}],'total':1,'page':1,'page_size':20}"));

        var response = await client.Models.ListAsync();

        Assert.Single(response.Models);
        Assert.Equal("/v1/models", handler.LastRequest!.RequestUri!.AbsolutePath);
        Assert.Equal(string.Empty, handler.LastRequest.RequestUri.Query);
    }

    [Fact]
    public async Task Models_ListAsync_WithFilters_SendsQueryParameters()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'models':[],'total':0,'page':2,'page_size':5}"));

        await client.Models.ListAsync(new ModelListParams
        {
            Category = "chat",
            Vendor = "openai",
            Search = "gpt",
            Page = 2,
            PageSize = 5,
        });

        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("category=chat", query);
        Assert.Contains("vendor=openai", query);
        Assert.Contains("search=gpt", query);
        Assert.Contains("page=2", query);
        Assert.Contains("page_size=5", query);
    }

    [Fact]
    public async Task Models_GetAsync_ReturnsDetail()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'model':{'id':'m1','vendor':'openai'},'input_schema':{'type':'object'}}"));

        var response = await client.Models.GetAsync("m1");

        Assert.Equal("m1", response.Model.Id);
        Assert.Equal("/v1/models/m1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Models_PricingAsync_ReturnsEstimate()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'model':'m1','estimated_dt':2.5,'estimated_usd':0.01,'unit':'request'}"));

        var response = await client.Models.PricingAsync("m1", new Dictionary<string, object?> { ["n"] = 1 });

        Assert.Equal(2.5, response.EstimatedDt);
        Assert.Equal("/v1/pricing/estimate", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Models_GetPricingAsync_ReturnsCatalogPricing()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'model_id':'m1','pricing':{'credits':2.5,'unit':'1M tokens','free':false},'usd_to_dt':300}"));

        var response = await client.Models.GetPricingAsync("m1");

        Assert.Equal("m1", response.ModelId);
        Assert.Equal(2.5, response.Pricing.Credits);
        Assert.Equal(300, response.UsdToDt);
        Assert.Equal("/v1/models/m1/pricing", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Wallet
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Wallet_BalanceAsync_ReturnsBalance()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'balance_dt':100.5,'subscription_dt':50,'payg_dt':50.5,'daily_dt_used':2}"));

        var balance = await client.Wallet.BalanceAsync();

        Assert.Equal(100.5, balance.BalanceDt);
        Assert.Equal("http://localhost/v1/wallet/balance", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task Wallet_TransactionsAsync_ReturnsSinglePage()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'transactions':[{'id':'t1','amount_dt':-1,'balance_after_dt':99,'created_at':'2026-01-01'}],'has_more':false}"));

        var result = await client.Wallet.TransactionsAsync();

        Assert.Single(result.Transactions);
        Assert.False(result.HasMore);
    }

    [Fact]
    public async Task Wallet_TransactionsAutoPaginateAsync_WalksAllPages()
    {
        var (client, handler) = CreateClient();
        var page = 0;
        handler.Handler = req =>
        {
            page++;
            return page == 1
                ? JsonResponse(HttpStatusCode.OK, Json(
                    "{'transactions':[{'id':'t1','amount_dt':-1,'balance_after_dt':99,'created_at':'2026-01-01T00:00:00Z'}],'has_more':true}"))
                : JsonResponse(HttpStatusCode.OK, Json(
                    "{'transactions':[{'id':'t2','amount_dt':-2,'balance_after_dt':97,'created_at':'2026-01-02T00:00:00Z'}],'has_more':false}"));
        };

        var result = await client.Wallet.TransactionsAsync(new TransactionParams { AutoPaginate = true });

        Assert.Equal(2, result.Transactions.Count);
        Assert.False(result.HasMore);
        Assert.Equal(2, page);
    }

    [Fact]
    public async Task Wallet_SetAlertThresholdAsync_SendsThresholdInBody()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Wallet.SetAlertThresholdAsync(500);

        Assert.Contains("\"threshold_dt\":500", handler.LastRequestBody);
        Assert.Equal("/v1/wallet/alert-threshold", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Wallet_EstimateCostAsync_ReturnsEstimate()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'model':'m1','estimated_dt':1.2,'estimated_usd':0.02}"));

        var result = await client.Wallet.EstimateCostAsync("m1", null);

        Assert.Equal(1.2, result.EstimatedDt);
        Assert.Contains("\"parameters\":{}", handler.LastRequestBody);
    }

    // ---------------------------------------------------------------------
    // Billing
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Billing_ListPacksAsync_ReturnsPacks()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'packs':[{'slug':'starter','dt_amount':1000,'bonus_dt':100,'total_dt':1100,'price_usd':9.99}]}"));

        var packs = await client.Billing.ListPacksAsync();

        Assert.Single(packs);
        Assert.Equal("starter", packs[0].Slug);
    }

    [Fact]
    public async Task Billing_CheckoutAsync_ReturnsCheckoutSession()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'checkout_url':'https://pay/x','order_id':'ord_1','pack_slug':'starter','dt_amount':1100}"));

        var result = await client.Billing.CheckoutAsync("starter");

        Assert.Equal("ord_1", result.OrderId);
        Assert.Contains("\"pack_slug\":\"starter\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Billing_GetInvoiceAsync_ReturnsRawBytes()
    {
        var (client, handler) = CreateClient();
        var pdfBytes = new byte[] { 0x25, 0x50, 0x44, 0x46 };
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(pdfBytes) };

        var bytes = await client.Billing.GetInvoiceAsync("txn_1");

        Assert.Equal(pdfBytes, bytes);
        Assert.Equal("/v1/billing/invoice/txn_1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Billing_ReconcileAsync_PostsAndReturnsReconcileResult()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'checked':2,'completed':['ord_1','ord_2'],'dt_credited':2500}"));

        var result = await client.Billing.ReconcileAsync();

        Assert.Equal(2, result.Checked);
        Assert.Equal(2500, result.DtCredited);
        Assert.Equal(new[] { "ord_1", "ord_2" }, result.Completed);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/billing/checkout/reconcile", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Webhooks
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Webhooks_GetConfigAsync_ReturnsConfig()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'url':'https://hook.example.com','events':['generation.completed'],'is_active':true}"));

        var config = await client.Webhooks.GetConfigAsync();

        Assert.True(config.IsActive);
        Assert.Equal("https://hook.example.com", config.Url);
    }

    [Fact]
    public async Task Webhooks_SetConfigAsync_SendsAndReturnsConfig()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'url':'https://hook.example.com','events':['generation.completed'],'is_active':true}"));

        var result = await client.Webhooks.SetConfigAsync(new SetWebhookRequest
        {
            Url = "https://hook.example.com",
            Events = new List<string> { "generation.completed" },
        });

        Assert.True(result.IsActive);
        Assert.Contains("\"url\":\"https://hook.example.com\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Webhooks_DeleteConfigAsync_CompletesWithoutError()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Webhooks.DeleteConfigAsync();

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("/v1/webhooks/config", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Webhooks_ListDeliveriesAsync_ReturnsSinglePage()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'deliveries':[{'id':'d1','event':'x','created_at':'2026-01-01'}],'has_more':false}"));

        var result = await client.Webhooks.ListDeliveriesAsync();

        Assert.Single(result.Deliveries);
    }

    [Fact]
    public async Task Webhooks_ListDeliveriesAsync_AutoPaginate_WalksAllPages()
    {
        var (client, handler) = CreateClient();
        var page = 0;
        handler.Handler = req =>
        {
            page++;
            return page == 1
                ? JsonResponse(HttpStatusCode.OK, Json(
                    "{'deliveries':[{'id':'d1','event':'x','created_at':'2026-01-01T00:00:00Z'}],'has_more':true}"))
                : JsonResponse(HttpStatusCode.OK, Json(
                    "{'deliveries':[{'id':'d2','event':'y','created_at':'2026-01-02T00:00:00Z'}],'has_more':false}"));
        };

        var result = await client.Webhooks.ListDeliveriesAsync(new DeliveryParams { AutoPaginate = true, Limit = 50 });

        Assert.Equal(2, result.Deliveries.Count);
        Assert.False(result.HasMore);
    }

    // ---------------------------------------------------------------------
    // Files
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Files_ListAsync_ReturnsFilesField()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'files':[{'id':'f1','filename':'a.txt','bytes':10}]}"));

        var files = await client.Files.ListAsync();

        Assert.Single(files);
        Assert.Equal("f1", files[0].Id);
    }

    [Fact]
    public async Task Files_ListAsync_FallsBackToDataField()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'data':[{'id':'f2','filename':'b.txt','bytes':20}]}"));

        var files = await client.Files.ListAsync();

        Assert.Single(files);
        Assert.Equal("f2", files[0].Id);
    }

    [Fact]
    public async Task Files_UploadAsync_SendsMultipartAndReturnsFileObject()
    {
        var (client, handler) = CreateClient();
        var tempPath = Path.Combine(Path.GetTempPath(), $"aiutils-test-{Guid.NewGuid():N}.txt");
        await File.WriteAllTextAsync(tempPath, "hello world");
        try
        {
            var fileName = Path.GetFileName(tempPath);
            handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
                $"{{'id':'f3','filename':'{fileName}','purpose':'batch','bytes':11}}"));

            var file = await client.Files.UploadAsync(tempPath, "batch");

            Assert.Equal("f3", file.Id);
            Assert.Equal("batch", file.Purpose);
            Assert.IsType<MultipartFormDataContent>(handler.LastRequest!.Content);
            Assert.Contains("name=file", handler.LastRequestBody);
            Assert.Contains("name=purpose", handler.LastRequestBody);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }

    [Fact]
    public async Task Files_UploadAsync_ThrowsFileNotFoundExceptionWhenMissing()
    {
        var (client, _) = CreateClient();
        var missingPath = Path.Combine(Path.GetTempPath(), $"does-not-exist-{Guid.NewGuid():N}.bin");

        await Assert.ThrowsAsync<FileNotFoundException>(() => client.Files.UploadAsync(missingPath, "batch"));
    }

    // ---------------------------------------------------------------------
    // Audio transcriptions
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Audio_TranscribeAsync_SendsJsonBodyAndReturnsText()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'asr-1','object':'audio.transcription','text':'hello world','model':'fal/whisper'," +
            "'dt_consumed':1,'created_at':1700000000.0}"));

        var result = await client.Audio.TranscribeAsync(new AudioTranscriptionRequest
        {
            Model = "fal/whisper",
            AudioUrl = "https://cdn.example.com/a.mp3",
            Language = "en",
        });

        Assert.Equal("asr-1", result.Id);
        Assert.Equal("hello world", result.Text);
        Assert.Equal("fal/whisper", result.Model);
        Assert.Equal(1, result.DtConsumed);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/audio/transcriptions", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"audio_url\":\"https://cdn.example.com/a.mp3\"", handler.LastRequestBody);
        Assert.Contains("\"language\":\"en\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Files_ArtifactsAsync_ReturnsArtifacts()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'artifacts':[{'id':'f1','filename':'refunds-deck.html','content_type':'text/html','bytes':1024," +
            "'created_at':1700000000,'expires_at':1700000000,'retention':'Kept indefinitely — this account has a vault.'," +
            "'question':'how do refunds work?','run_id':'run_1','open_url':'/v1/files/f1/content'}],'count':1}"));

        var artifacts = await client.Files.ArtifactsAsync(limit: 10);

        Assert.Single(artifacts);
        Assert.Equal("refunds-deck.html", artifacts[0]["filename"]);
        Assert.Equal((long)1024, artifacts[0]["bytes"]);
        Assert.Equal("how do refunds work?", artifacts[0]["question"]);
        Assert.Equal("/v1/artifacts", handler.LastRequest!.RequestUri!.AbsolutePath);
        Assert.Contains("limit=10", handler.LastRequest.RequestUri.Query);
    }

    [Fact]
    public async Task Files_GetMetadataAsync_ReturnsMetadata()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'file-1','filename':'report.pdf','content_type':'application/pdf','bytes_stored':512," +
            "'bytes_original':1024,'compression':'zstd','checksum_sha256':'abc123','encrypted':true," +
            "'created_at':1750000000,'expires_at':null,'vaulted':true,'project_id':'proj-1'," +
            "'uploaded_by_key_id':'key-1','purpose':'general'}"));

        var meta = await client.Files.GetMetadataAsync("file-1");

        Assert.Equal("report.pdf", meta.Filename);
        Assert.Equal("abc123", meta.ChecksumSha256);
        Assert.True(meta.Encrypted);
        Assert.True(meta.Vaulted);
        Assert.Null(meta.ExpiresAt);
        Assert.Equal(1750000000L, meta.CreatedAt);
        Assert.Equal("/v1/files/file-1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Files_DownloadAsync_ReturnsRawBytes()
    {
        var (client, handler) = CreateClient();
        var pdfBytes = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34 };
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(pdfBytes) };

        var bytes = await client.Files.DownloadAsync("file-1");

        Assert.Equal(pdfBytes, bytes);
        Assert.Equal("/v1/files/file-1/content", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Files_DeleteAsync_SendsDelete()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'id':'file-1','deleted':true}"));

        await client.Files.DeleteAsync("file-1");

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("/v1/files/file-1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Tools
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Tools_GenresAsync_ReturnsGenres()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'genres':[{'slug':'image','name':'Image Tools','tools':[{'slug':'upscaler','name':'Upscaler'}]}]}"));

        var genres = await client.Tools.GenresAsync();

        Assert.Single(genres);
        Assert.Equal("image", genres[0].Slug);
        Assert.Single(genres[0].Tools);
    }

    [Fact]
    public async Task Tools_ExecuteAsync_ReturnsResult()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'status':'completed','generation_id':'gen_9','output':{'url':'https://x/out.png'}}"));

        var result = await client.Tools.ExecuteAsync("upscaler", new Dictionary<string, object?> { ["image_url"] = "https://x/in.png" });

        Assert.Equal("completed", result.Status);
        Assert.Equal("gen_9", result.GenerationId);
        Assert.Equal("/v1/tools/upscaler/execute", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Batch
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Batch_CreateAsync_ReturnsResponse()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'batch_id':'batch_1','status':'processing'}"));

        var items = new List<BatchRequestItem>
        {
            new() { Method = "POST", Path = "/v1/chat/completions", Body = new Dictionary<string, object?> { ["model"] = "m1" } },
        };
        var result = await client.Batch.CreateAsync(items);

        Assert.Equal("batch_1", result.BatchId);
        Assert.Contains("\"requests\":[", handler.LastRequestBody);
    }

    [Fact]
    public async Task Batch_StatusAsync_ReturnsResults()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'batch_id':'batch_1','status':'completed','results':[{'status':200,'body':{'ok':true}}]}"));

        var result = await client.Batch.StatusAsync("batch_1");

        Assert.Equal("completed", result.Status);
        Assert.Single(result.Results!);
        Assert.Equal("/v1/batch/batch_1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Teams
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Teams_CreateAsync_ReturnsTeam()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'id':'team_1','name':'Engineering','owner_id':'dev_1'}"));

        var team = await client.Teams.CreateAsync("Engineering");

        Assert.Equal("team_1", team.Id);
        Assert.Contains("\"name\":\"Engineering\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Teams_ListAsync_ReturnsTeams()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'teams':[{'id':'team_1','name':'Engineering'}]}"));

        var teams = await client.Teams.ListAsync();

        Assert.Single(teams);
    }

    [Fact]
    public async Task Teams_GetAsync_ReturnsTeam()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'id':'team_1','name':'Engineering'}"));

        var team = await client.Teams.GetAsync("team_1");

        Assert.Equal("Engineering", team.Name);
        Assert.Equal("/v1/teams/team_1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Teams_AddMemberAsync_DefaultsRoleToMember()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Teams.AddMemberAsync("team_1", "dev_2");

        Assert.Contains("\"role\":\"member\"", handler.LastRequestBody);
        Assert.Equal("/v1/teams/team_1/members", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Teams_AddMemberAsync_UsesExplicitRole()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Teams.AddMemberAsync("team_1", "dev_2", "admin");

        Assert.Contains("\"role\":\"admin\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Teams_RemoveMemberAsync_SendsDelete()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Teams.RemoveMemberAsync("team_1", "dev_2");

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("/v1/teams/team_1/members/dev_2", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Teams_AssignKeyAsync_SendsKeyAndTeamIds()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.NoContent);

        await client.Teams.AssignKeyAsync("key_1", "team_1");

        Assert.Contains("\"key_id\":\"key_1\"", handler.LastRequestBody);
        Assert.Contains("\"team_id\":\"team_1\"", handler.LastRequestBody);
        Assert.Equal("/v1/teams/assign-key", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Teams_ListKeysAsync_ReturnsKeys()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'keys':[{'key_id':'key_1','prefix':'ak_','label':'default'}]}"));

        var keys = await client.Teams.ListKeysAsync("team_1");

        Assert.Single(keys);
        Assert.Equal("key_1", keys[0].KeyId);
    }

    // ---------------------------------------------------------------------
    // Usage
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Usage_RequestsAsync_ReturnsListWithFilters()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'requests':[{'id':'req_1','model':'m1','status':200}],'has_more':false}"));

        var result = await client.Usage.RequestsAsync(new UsageRequestParams { Limit = 10, Model = "m1", Status = "success" });

        Assert.Single(result.Requests);
        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("limit=10", query);
        Assert.Contains("model=m1", query);
        Assert.Contains("status=success", query);
    }

    [Fact]
    public async Task Usage_ByKeyAsync_ReturnsReport()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'keys':[{'key_id':'key_1','request_count':5}],'period_days':30}"));

        var report = await client.Usage.ByKeyAsync(30);

        Assert.Single(report.Keys);
        Assert.Contains("days=30", handler.LastRequest!.RequestUri!.Query);
    }

    [Fact]
    public async Task Usage_AnalyticsDailyAsync_ReturnsRawDictionary()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'days':[{'date':'2026-01-01','requests':10}]}"));

        var result = await client.Usage.AnalyticsDailyAsync(7);

        Assert.True(result.ContainsKey("days"));
        Assert.Contains("days=7", handler.LastRequest!.RequestUri!.Query);
    }

    // ---------------------------------------------------------------------
    // Referrals
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Referrals_StatusAsync_ReturnsStatus()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'referral_code':'ABC123','reward_dt':100,'total_referrals':2,'total_earned_dt':200}"));

        var status = await client.Referrals.StatusAsync();

        Assert.Equal("ABC123", status.ReferralCode);
        Assert.Equal(2, status.TotalReferrals);
    }

    [Fact]
    public async Task Referrals_EnrollAsync_ReturnsEnrollment()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'status':'enrolled','referral_code':'ABC123'}"));

        var result = await client.Referrals.EnrollAsync();

        Assert.Equal("enrolled", result.Status);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
    }

    [Fact]
    public async Task Referrals_ClaimAsync_SendsReferralCodeAndReturnsResult()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'status':'claimed','reward_dt':50}"));

        var result = await client.Referrals.ClaimAsync("FRIEND50");

        Assert.Equal("claimed", result.Status);
        Assert.Equal(50, result.RewardDt);
        Assert.Contains("\"referral_code\":\"FRIEND50\"", handler.LastRequestBody);
    }

    // ---------------------------------------------------------------------
    // Account
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Account_MeAsync_ReturnsAccount()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'dev_12345678','portal_user_id':42,'display_name':'Ada','account_type':'payg'," +
            "'is_sandbox':false,'is_verified_developer':true,'status':'active','created_at':'2026-01-01T00:00:00Z'}"));

        var account = await client.Account.MeAsync();

        Assert.Equal("dev_12345678", account.Id);
        Assert.Equal("Ada", account.DisplayName);
        Assert.Equal(42, account.PortalUserId);
        Assert.True(account.IsVerifiedDeveloper);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("/v1/account", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Account_NotificationsAsync_SendsLimitAndUnreadOnly()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'count':1,'unread':1,'items':[{'id':'n1','type':'vault.lapsed','title':'Vault lapsed'," +
            "'body':'Your vault is read-only.','is_read':false,'action_url':'/billing/top-up','created_at':'2026-01-01T00:00:00Z'}]}"));

        var result = await client.Account.NotificationsAsync(unreadOnly: true, limit: 25);

        Assert.Single(result.Items);
        Assert.Equal(1, result.Unread);
        Assert.Equal("n1", result.Items[0].Id);
        Assert.False(result.Items[0].IsRead);
        Assert.Equal("vault.lapsed", result.Items[0].Type);
        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("limit=25", query);
        Assert.Contains("unread_only=true", query);
        Assert.Equal("/v1/notifications", handler.LastRequest.RequestUri.AbsolutePath);
    }

    [Fact]
    public async Task Account_MarkNotificationsReadAsync_SendsNotificationIdAndReturnsMarked()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'marked':3}"));

        var marked = await client.Account.MarkNotificationsReadAsync("n1");

        Assert.Equal(3, marked);
        Assert.Contains("\"notification_id\":\"n1\"", handler.LastRequestBody);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/notifications/read", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Account_MarkNotificationsReadAsync_AllSendsEmptyBody()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'marked':5}"));

        await client.Account.MarkNotificationsReadAsync();

        Assert.Equal("{}", handler.LastRequestBody);
    }

    [Fact]
    public async Task Account_DisplayLabelAsync_UsesDisplayNameWhenPresent()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'id':'dev_12345678','display_name':'Ada'}"));

        var label = await client.Account.DisplayLabelAsync();

        Assert.Equal("Ada", label);
    }

    [Fact]
    public async Task Account_DisplayLabelAsync_FallsBackToIdPrefixWhenNoName()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'id':'dev_12345678','display_name':null}"));

        var label = await client.Account.DisplayLabelAsync();

        Assert.Equal("Account dev_1234", label);
    }

    [Fact]
    public async Task Account_AuditAsync_ReturnsEntriesWithFilters()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'count':1,'entries':[{'id':'a1','action':'vault.subscribe','resource_type':'vault'," +
            "'changes':{'tier':'vault_15'},'created_at':'2026-01-01T00:00:00Z'}]}"));

        var entries = await client.Account.AuditAsync(resourceType: "vault", action: "vault.subscribe", limit: 10);

        Assert.Single(entries);
        Assert.Equal("vault.subscribe", entries[0]["action"]);
        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("resource_type=vault", query);
        Assert.Contains("action=vault.subscribe", query);
        Assert.Contains("limit=10", query);
        Assert.Equal("/v1/audit", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Vault
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Vault_TiersAsync_ReturnsTiers()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'tiers':[{'tier':'vault_15','capacity_bytes':16106127360,'capacity_gb':15,'monthly_dt':2000}]," +
            "'period_days':30}"));

        var tiers = await client.Vault.TiersAsync();

        Assert.Single(tiers);
        Assert.Equal("vault_15", tiers[0]["tier"]);
        Assert.Equal((long)2000, tiers[0]["monthly_dt"]);
        Assert.Equal((long)16106127360, tiers[0]["capacity_bytes"]);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("/v1/vault/tiers", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Vault_GetAsync_ReturnsVault()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'vault':{'id':'v_1','tier':'vault_50','capacity_bytes':53687091200,'bytes_used':1024," +
            "'bytes_available':53687090176,'status':'active','monthly_dt':5000,'current_period_end':'2026-02-01T00:00:00Z'}}"));

        var vault = await client.Vault.GetAsync();

        Assert.NotNull(vault);
        Assert.Equal("vault_50", vault!.Tier);
        Assert.Equal((long)53687091200, vault.CapacityBytes);
        Assert.Equal((long)53687090176, vault.BytesAvailable);
        Assert.Equal("/v1/vault", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Vault_GetAsync_ReturnsNullWhenNoVault()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json("{'vault':null}"));

        var vault = await client.Vault.GetAsync();

        Assert.Null(vault);
    }

    [Fact]
    public async Task Vault_SubscribeAsync_ValidatesTierBeforeSending()
    {
        var (client, _) = CreateClient();

        await Assert.ThrowsAsync<ArgumentException>(() => client.Vault.SubscribeAsync("vault_999"));
    }

    [Fact]
    public async Task Vault_SubscribeAsync_SendsTierAndReturnsVault()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'vault_id':'v_1','tier':'vault_15','reason':'subscribe','capacity_bytes':16106127360," +
            "'monthly_dt':2000,'status':'active','current_period_end':'2026-02-01T00:00:00Z','dt_charged':2000}"));

        var vault = await client.Vault.SubscribeAsync("vault_15");

        Assert.Equal("v_1", vault.VaultId);
        Assert.Equal("active", vault.Status);
        Assert.Equal((long)2000, vault.DtCharged);
        Assert.Contains("\"tier\":\"vault_15\"", handler.LastRequestBody);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/vault", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // RAG
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Rag_CreateCollectionAsync_SendsNameKindDescription()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'col_1','name':'handbook','kind':'user','dimension':1024,'embedding_model':'bge-m3'," +
            "'created_at':'2026-01-01T00:00:00Z'}"));

        var collection = await client.Rag.CreateCollectionAsync("handbook", description: "HR policies");

        Assert.Equal("handbook", collection.Name);
        Assert.Equal("user", collection.Kind);
        Assert.Equal(1024, collection.Dimension);
        Assert.Equal("bge-m3", collection.EmbeddingModel);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/rag/collections", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"name\":\"handbook\"", handler.LastRequestBody);
        Assert.Contains("\"kind\":\"user\"", handler.LastRequestBody);
        Assert.Contains("\"description\":\"HR policies\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Rag_SearchAsync_ReturnsResults()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'results':[{'id':'chunk_1','content':'Refunds are processed within 5 days','score':0.87," +
            "'semantic_score':0.9,'keyword_score':0.1,'collection':'handbook','title':'Refund policy'," +
            "'chunk_index':2,'document_id':'doc_1'}],'count':1,'query':'refunds'}"));

        var results = await client.Rag.SearchAsync("refunds", collection: "handbook", topK: 3, rerank: true);

        Assert.Single(results);
        Assert.Equal("chunk_1", results[0].Id);
        Assert.Equal("handbook", results[0].Collection);
        Assert.Equal(0.87, results[0].Score);
        Assert.Equal((long)2, results[0].ChunkIndex);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/rag/search", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"top_k\":3", handler.LastRequestBody);
        Assert.Contains("\"semantic_weight\":0.7", handler.LastRequestBody);
        Assert.Contains("\"rerank\":true", handler.LastRequestBody);
        Assert.Contains("\"include_self_learning\":false", handler.LastRequestBody);
        Assert.Contains("\"collection\":\"handbook\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task Rag_ListCollectionsAsync_ReturnsCollections()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'collections':[{'id':'col_1','name':'handbook','kind':'user','document_count':2," +
            "'chunk_count':8,'created_at':'2026-01-01T00:00:00Z'}],'total':1}"));

        var collections = await client.Rag.ListCollectionsAsync();

        Assert.Single(collections);
        Assert.Equal((long)8, collections[0].ChunkCount);
        Assert.Equal("/v1/rag/collections", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Rag_IngestAsync_SendsBodyAndReturnsResult()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'document_id':'doc_1','collection':'handbook','chunks':3,'skipped':false}"));

        var result = await client.Rag.IngestAsync("handbook", "Some content", title: "Policy", sourceType: "url");

        Assert.Equal("doc_1", result.DocumentId);
        Assert.Equal((long)3, result.Chunks);
        Assert.False(result.Skipped);
        Assert.Contains("\"collection\":\"handbook\"", handler.LastRequestBody);
        Assert.Contains("\"content\":\"Some content\"", handler.LastRequestBody);
        Assert.Contains("\"source_type\":\"url\"", handler.LastRequestBody);
        Assert.Equal("/v1/rag/ingest", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Rag_CorporaAsync_SendsSamplesAndFamily()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'count':1,'corpora':[{'name':'legal_cases','family':'legal','approx_rows':12000,'sample':'excerpt'}]}"));

        var corpora = await client.Rag.CorporaAsync(family: "legal", samples: true);

        Assert.Single(corpora);
        Assert.Equal("legal_cases", corpora[0]["name"]);
        var query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("samples=true", query);
        Assert.Contains("family=legal", query);
        Assert.Equal("/v1/rag/corpora", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    // ---------------------------------------------------------------------
    // Error classification
    // ---------------------------------------------------------------------

    [Fact]
    public async Task Errors_401_ThrowsAuthenticationException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.Unauthorized, "Invalid API key");

        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => client.Wallet.BalanceAsync());
        Assert.Equal(401, ex.StatusCode);
        Assert.Equal("Invalid API key", ex.ApiMessage);
    }

    [Fact]
    public async Task Errors_402_ThrowsInsufficientDtException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.PaymentRequired, "Not enough DT");

        var ex = await Assert.ThrowsAsync<InsufficientDtException>(() =>
            client.Chat.CreateAsync(new ChatRequest { Model = "m", Messages = new List<ChatMessage>() }));
        Assert.Equal(402, ex.StatusCode);
    }

    [Fact]
    public async Task Errors_403_ThrowsForbiddenException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.Forbidden, "Scope not allowed");

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() => client.Teams.ListAsync());
        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public async Task Errors_429_ThrowsRateLimitExceptionWithRetryAfter()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req =>
        {
            var response = ErrorResponse(HttpStatusCode.TooManyRequests, "Slow down");
            response.Headers.Add("Retry-After", "30");
            return response;
        };

        var ex = await Assert.ThrowsAsync<RateLimitException>(() => client.Models.ListAsync());
        Assert.Equal("30", ex.RetryAfter);
        Assert.Equal(429, ex.StatusCode);
    }

    [Fact]
    public async Task Errors_502_ThrowsProviderException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.BadGateway, "Upstream provider error");

        var ex = await Assert.ThrowsAsync<ProviderException>(() =>
            client.Images.GenerateAsync(new ImageRequest { Model = "m", Prompt = "p" }));
        Assert.Equal(502, ex.StatusCode);
    }

    [Fact]
    public async Task Errors_503_ThrowsProviderException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.ServiceUnavailable, "Provider down");

        var ex = await Assert.ThrowsAsync<ProviderException>(() =>
            client.Embeddings.CreateAsync(new EmbeddingRequest { Input = "x" }));
        Assert.Equal(503, ex.StatusCode);
    }

    [Fact]
    public async Task Errors_422_ThrowsGenericApiException()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.UnprocessableEntity, "Validation failed");

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.Generations.GetAsync("gen_x"));
        Assert.Equal(422, ex.StatusCode);
        Assert.Equal("Validation failed", ex.ApiMessage);
    }

    [Fact]
    public async Task Errors_ExceptionMessage_IncludesStatusCode()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => ErrorResponse(HttpStatusCode.Unauthorized, "Invalid API key");

        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => client.Wallet.BalanceAsync());
        Assert.Contains("aiutils:", ex.Message);
        Assert.Contains("HTTP 401", ex.Message);
    }

    [Fact]
    public async Task Errors_UsesDetailFieldWhenErrorObjectMissing()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.BadRequest, Json("{'detail':'bad input'}"));

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.Wallet.BalanceAsync());
        Assert.Equal("bad input", ex.ApiMessage);
    }

    [Fact]
    public async Task Errors_UnknownBody_FallsBackToUnknownError()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => new HttpResponseMessage(HttpStatusCode.InternalServerError);

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.Wallet.BalanceAsync());
        Assert.Equal("unknown error", ex.ApiMessage);
    }
}

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AiUtils.Sdk;
using AiUtils.Sdk.Exceptions;
using AiUtils.Sdk.Models;
using Xunit;

namespace AiUtils.Sdk.Tests;

/// <summary>Quantum module tests — <see cref="Quantum"/> (backends, circuits, anneal).</summary>
public sealed class QuantumTests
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

    private static string Json(string singleQuotedJson) => singleQuotedJson.Replace('\'', '"');

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }

    [Fact]
    public void Client_QuantumProperty_IsNotNull()
    {
        var (client, _) = CreateClient();
        Assert.NotNull(client.Quantum);
    }

    [Fact]
    public async Task Quantum_BackendsAsync_ParsesBackendsAndCount()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'backends':[{'name':'local','label':'Local Simulator','type':'local','is_available':true," +
            "'cost_model':{'billing':'free','description':'Runs locally'}}],'count':1}"));

        var backends = await client.Quantum.BackendsAsync();

        Assert.Equal(1, backends.Count);
        Assert.Single(backends.Backends);
        Assert.Equal("local", backends.Backends[0].Name);
        Assert.Equal("Local Simulator", backends.Backends[0].Label);
        Assert.True(backends.Backends[0].IsAvailable);
        Assert.Equal("free", backends.Backends[0].CostModel!.Billing);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("/v1/quantum/backends", handler.LastRequest.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Quantum_SubmitCircuitAsync_SendsPathAndBodyAndParsesCounts()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'job_id':'j1','status':'completed','backend':'local','dt_reserved':0,'dt_consumed':0," +
            "'result':{'counts':{'00':512,'11':512}}}"));

        var gates = new List<QuantumGate>
        {
            new() { Type = "h", Targets = new List<int> { 0 } },
            new() { Type = "cx", Targets = new List<int> { 0, 1 } },
        };

        var response = await client.Quantum.SubmitCircuitAsync(gates, numQubits: 2, shots: 1024);

        Assert.Equal("j1", response.JobId);
        Assert.Equal("completed", response.Status);
        Assert.Equal("local", response.Backend);
        Assert.Equal(512, response.Result!.Counts["00"]);
        Assert.Equal(512, response.Result!.Counts["11"]);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/quantum/circuits", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"backend\":\"local\"", handler.LastRequestBody);
        Assert.Contains("\"num_qubits\":2", handler.LastRequestBody);
        Assert.Contains("\"type\":\"h\"", handler.LastRequestBody);
        Assert.Contains("\"shots\":1024", handler.LastRequestBody);
        Assert.Contains("\"measurements\":[]", handler.LastRequestBody);
    }

    [Fact]
    public async Task Quantum_GetCircuitAsync_ReturnsJob()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'id':'j1','backend_id':'local','problem_type':'circuit','status':'completed','shots':1024," +
            "'dt_reserved':0,'dt_consumed':0,'result':{'counts':{'00':512,'11':512}}," +
            "'error_code':null,'created_at':'2026-12-30T00:00:00Z','completed_at':'2026-12-30T00:00:01Z'}"));

        var job = await client.Quantum.GetCircuitAsync("j1");

        Assert.Equal("j1", job.Id);
        Assert.Equal("local", job.BackendId);
        Assert.Equal("circuit", job.ProblemType);
        Assert.Equal("completed", job.Status);
        Assert.Equal(1024, job.Shots);
        Assert.Equal(512, job.Result!.Counts["00"]);
        Assert.Null(job.ErrorCode);
        Assert.Equal("2026-12-30T00:00:00Z", job.CreatedAt);
        Assert.Equal("/v1/quantum/circuits/j1", handler.LastRequest!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Quantum_AnnealAsync_SendsQuboAndReturnsResult()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.OK, Json(
            "{'job_id':'j2','status':'completed','backend':'local','dt_reserved':0,'dt_consumed':0," +
            "'result':{'counts':{'10':512,'01':512}}}"));

        var response = await client.Quantum.AnnealAsync(
            new[] { new[] { -1.0, 2.0 }, new[] { 2.0, -1.0 } }, p: 1, topK: 1);

        Assert.Equal("j2", response.JobId);
        Assert.Equal("completed", response.Status);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/v1/quantum/anneal", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.Contains("\"qubo\":[[-1,2],[2,-1]]", handler.LastRequestBody);
        Assert.Contains("\"p\":1", handler.LastRequestBody);
        Assert.Contains("\"top_k\":1", handler.LastRequestBody);
    }

    [Fact]
    public async Task Quantum_SubmitCircuitAsync_MalformedGate422_RaisesApiExceptionWithCode()
    {
        var (client, handler) = CreateClient();
        handler.Handler = req => JsonResponse(HttpStatusCode.UnprocessableEntity, Json(
            "{'error':{'code':'invalid_parameters'}}"));

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.Quantum.SubmitCircuitAsync(
            new List<QuantumGate> { new() { Type = "bad", Targets = new List<int> { 0 } } }, 1));

        Assert.Equal(422, ex.StatusCode);
        Assert.Equal("invalid_parameters", ex.Code);
    }
}

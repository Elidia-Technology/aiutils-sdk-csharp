# AiUtils C# SDK

.NET client for the [AiUtils Developer API](https://developer.aiutils.io). Zero external NuGet dependencies — built on `System.Net.Http` and `System.Text.Json`.

## Install

> The package is not published to NuGet yet — install from the GitHub source.

```bash
git clone https://github.com/Elidia-Technology/aiutils-sdk-csharp
dotnet add reference aiutils-sdk-csharp/AiUtils.Sdk.csproj
```

Requires .NET 6.0+.

## Quick Start

```csharp
using AiUtils.Sdk;
using AiUtils.Sdk.Models;

using var client = new AiUtilsClient("ak-dev-YOUR_KEY");

var response = await client.Chat.CreateAsync(new ChatRequest
{
    Model = "gpt-4o",
    Messages = new List<ChatMessage>
    {
        new() { Role = "user", Content = "Hello!" }
    }
});

Console.WriteLine(response.Choices[0].Message.Content);
```

## Configuration

```csharp
using var client = new AiUtilsClient("ak-dev-YOUR_KEY", new AiUtilsOptions
{
    BaseUrl = "https://custom-gateway.example.com",
    Timeout = TimeSpan.FromSeconds(120),
    MaxRetries = 3,
});
```

## Namespaces

| Namespace       | Methods |
|-----------------|---------|
| `Chat`          | `CreateAsync`, `StreamAsync` |
| `Images`        | `GenerateAsync` |
| `Embeddings`    | `CreateAsync` |
| `Generations`   | `CreateAsync`, `GetAsync`, `StreamAsync` |
| `Models`        | `ListAsync`, `GetAsync`, `PricingAsync` |
| `Wallet`        | `BalanceAsync`, `TransactionsAsync`, `SetAlertThresholdAsync`, `EstimateCostAsync` |
| `Billing`       | `ListPacksAsync`, `CheckoutAsync`, `GetInvoiceAsync` |
| `Webhooks`      | `GetConfigAsync`, `SetConfigAsync`, `DeleteConfigAsync`, `ListDeliveriesAsync` |
| `Files`         | `UploadAsync`, `ListAsync` |
| `Tools`         | `GenresAsync`, `ExecuteAsync` |
| `Batch`         | `CreateAsync`, `StatusAsync` |
| `Teams`         | `CreateAsync`, `ListAsync`, `GetAsync`, `AddMemberAsync`, `RemoveMemberAsync`, `AssignKeyAsync`, `ListKeysAsync` |
| `Usage`         | `RequestsAsync`, `ByKeyAsync`, `AnalyticsDailyAsync`, `AnalyticsByModelAsync`, `AnalyticsByProviderAsync`, `AnalyticsTopEndpointsAsync` |
| `Referrals`     | `StatusAsync`, `EnrollAsync`, `ClaimAsync` |
| `Quantum`       | `BackendsAsync`, `SubmitCircuitAsync`, `GetCircuitAsync`, `AnnealAsync` |

## Streaming

### Chat

```csharp
using AiUtils.Sdk;
using AiUtils.Sdk.Models;

using var client = new AiUtilsClient("ak-dev-YOUR_KEY");

await foreach (var chunk in client.Chat.StreamAsync(new ChatRequest
{
    Model = "gpt-4o",
    Messages = new List<ChatMessage>
    {
        new() { Role = "user", Content = "Tell me a story" }
    }
}))
{
    Console.Write(chunk.Choices[0].Delta.Content);
}
```

### Generations

```csharp
await foreach (var evt in client.Generations.StreamAsync("gen-abc123"))
{
    Console.WriteLine(evt["status"]);
}
```

## Error Handling

All API errors are typed:

```csharp
using AiUtils.Sdk;
using AiUtils.Sdk.Exceptions;
using AiUtils.Sdk.Models;

using var client = new AiUtilsClient("ak-dev-YOUR_KEY");

var request = new ChatRequest
{
    Model = "gpt-4o",
    Messages = new List<ChatMessage>
    {
        new() { Role = "user", Content = "Hello!" }
    }
};

try
{
    var response = await client.Chat.CreateAsync(request);
}
catch (AuthenticationException)       { /* 401 — invalid or expired API key */ }
catch (InsufficientDtException)       { /* 402 — not enough DT balance */ }
catch (ForbiddenException)            { /* 403 — missing required scope */ }
catch (RateLimitException e)          { /* 429 — rate limited; e.RetryAfter has the wait */ }
catch (ProviderException)             { /* 502/503 — upstream provider issue */ }
catch (ApiException e)                { /* other 4xx/5xx; e.StatusCode, e.Message */ }
```

Auto-retry on 429 and 5xx with exponential backoff is built in (default 2 retries). Respects the `Retry-After` header.

## Auto-Pagination

Wallet transactions and webhook deliveries support auto-pagination:

```csharp
using AiUtils.Sdk;
using AiUtils.Sdk.Models;

using var client = new AiUtilsClient("ak-dev-YOUR_KEY");

var allTxns = await client.Wallet.TransactionsAsync(new TransactionParams { AutoPaginate = true });
// allTxns.Transactions contains ALL pages accumulated
```

## Quantum

Run quantum circuits and QUBO annealing on the DC API quantum surface.

```csharp
// List backends with real availability + billing model
var backends = await client.Quantum.BackendsAsync();
foreach (var b in backends.Backends)
    Console.WriteLine($"{b.Name}: available={b.IsAvailable}, billing={b.CostModel?.Billing}");

// Submit a circuit on a backend (default "local")
var job = await client.Quantum.SubmitCircuitAsync(
    gates: new List<QuantumGate>
    {
        new() { Type = "h", Targets = new List<int> { 0 } },
        new() { Type = "cx", Targets = new List<int> { 0, 1 } },
    },
    numQubits: 2,
    shots: 1024);
Console.WriteLine(job.JobId); // "job_abc123"

// Fetch the result (status, counts, dt_consumed)
var result = await client.Quantum.GetCircuitAsync(job.JobId);
Console.WriteLine(result.Status);               // "completed"
Console.WriteLine(result.Result?.Counts["11"]); // observation count

// Solve a QUBO on the local QAOA engine
var solution = await client.Quantum.AnnealAsync(
    qubo: new List<IReadOnlyList<double>>
    {
        new List<double> { -1, 2 },
        new List<double> { 2, -1 },
    },
    p: 1,
    topK: 1);
```

Gate shape is `{ "type": "<gate>", "targets": [<qubit>, ...] }`. Allowed types: `h`, `x`, `rx`,
`ry`, `rz`, `cx`, `zz` — `rx`/`ry`/`rz`/`zz` also carry an `angle`; `cx`/`zz` take two targets
`[control, target]`. Qubit 0 is the rightmost bit of a counts key.

### Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/v1/quantum/backends` | List backends with availability + billing model |
| POST | `/v1/quantum/circuits` | Submit a circuit |
| GET | `/v1/quantum/circuits/{job_id}` | Fetch a circuit job (status, counts, `dt_consumed`) |
| POST | `/v1/quantum/anneal` | Solve a QUBO on the local QAOA engine |

`local` is free; `pennylane` and `braket` are paid per shot. `braket` is unavailable until AWS
credentials are configured. A malformed gate returns HTTP 422; an unavailable backend returns 503.

## License

MIT

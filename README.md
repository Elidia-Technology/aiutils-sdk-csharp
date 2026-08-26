# AiUtils C# SDK

> **Build v1.0.0** — download `AiUtils.Sdk.1.0.0.nupkg` from the [GitHub Release](https://github.com/Elidia-Technology/aiutils-sdk-csharp/releases/tag/v1.0.0). Registry publishing (NuGet) is planned for a later stage.


.NET client for the [AiUtils Developer API](https://developer.aiutils.io). Zero external NuGet dependencies — built on `System.Net.Http` and `System.Text.Json`.

## Install

```bash
dotnet add package AiUtils.Sdk
```

Requires .NET 6.0+.

## Quick Start

```csharp
using AiUtils.Sdk;

using var client = new AiUtilsClient("ak-dev-YOUR_KEY");

var response = await client.Chat.CreateAsync(new Dictionary<string, object?>
{
    ["model"] = "gpt-4o",
    ["messages"] = new[] { new Dictionary<string, string> { ["role"] = "user", ["content"] = "Hello!" } }
});

Console.WriteLine(response["choices"]);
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

## Streaming

### Chat

```csharp
await foreach (var chunk in client.Chat.StreamAsync(new Dictionary<string, object?>
{
    ["model"] = "gpt-4o",
    ["messages"] = new[] { new Dictionary<string, string> { ["role"] = "user", ["content"] = "Tell me a story" } }
}))
{
    Console.Write(chunk["choices"]);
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
try
{
    var response = await client.Chat.CreateAsync(req);
}
catch (AuthenticationException)       { /* 401 — invalid or expired API key */ }
catch (InsufficientDTException)       { /* 402 — not enough DT balance */ }
catch (ForbiddenException)            { /* 403 — missing required scope */ }
catch (RateLimitException e)          { /* 429 — rate limited; e.RetryAfter has the wait */ }
catch (ProviderException)             { /* 502/503 — upstream provider issue */ }
catch (ApiException e)                { /* other 4xx/5xx; e.StatusCode, e.Message */ }
```

Auto-retry on 429 and 5xx with exponential backoff is built in (default 2 retries). Respects the `Retry-After` header.

## Auto-Pagination

Wallet transactions and webhook deliveries support auto-pagination:

```csharp
var allTxns = await client.Wallet.TransactionsAsync(autoPaginate: true);
// allTxns contains ALL pages accumulated
```

## License

MIT

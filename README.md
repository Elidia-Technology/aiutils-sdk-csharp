# AiUtils C# SDK

.NET client for the [AiUtils Developer API](https://developer.aiutils.io). Zero external NuGet dependencies — built on `System.Net.Http` and `System.Text.Json`.

## Install

```bash
dotnet add package AiUtils.Sdk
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

## License

MIT

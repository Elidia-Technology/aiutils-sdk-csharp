using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Resources;

namespace AiUtils.Sdk;

/// <summary>
/// The main client for the AiUtils Developer API. Implements <see cref="IDisposable"/>
/// for deterministic cleanup of the underlying HTTP resources.
/// </summary>
public sealed class AiUtilsClient : IDisposable
{
    private readonly HttpTransport _transport;

    /// <summary>Chat completions — create and stream.</summary>
    public ChatCompletions Chat { get; }

    /// <summary>Anthropic Messages — create and stream.</summary>
    public Messages Messages { get; }

    /// <summary>Image generation.</summary>
    public Images Images { get; }

    /// <summary>Text embeddings.</summary>
    public Embeddings Embeddings { get; }

    /// <summary>Async media generations (image, video, audio, 3D).</summary>
    public Generations Generations { get; }

    /// <summary>Model catalog and pricing.</summary>
    public Resources.Models Models { get; }

    /// <summary>DT wallet balance and transactions.</summary>
    public Wallet Wallet { get; }

    /// <summary>DT top-up packs and checkout.</summary>
    public Billing Billing { get; }

    /// <summary>Webhook configuration and delivery history.</summary>
    public Webhooks Webhooks { get; }

    /// <summary>File upload and listing.</summary>
    public Files Files { get; }

    /// <summary>Platform tools (genres, execution).</summary>
    public Tools Tools { get; }

    /// <summary>Batch request execution.</summary>
    public Batch Batch { get; }

    /// <summary>Team management.</summary>
    public Teams Teams { get; }

    /// <summary>Usage analytics and request logs.</summary>
    public Usage Usage { get; }

    /// <summary>Referral program.</summary>
    public Referrals Referrals { get; }

    /// <summary>Account identity, audit trail and notifications.</summary>
    public Account Account { get; }

    /// <summary>Vault subscription (paid file storage).</summary>
    public Vault Vault { get; }

    /// <summary>Retrieval-augmented generation — ingest and search collections.</summary>
    public Rag Rag { get; }

    /// <summary>Audio transcription (speech-to-text).</summary>
    public Audio Audio { get; }

    /// <summary>Quantum computing — backends, circuits and QUBO annealing.</summary>
    public Quantum Quantum { get; }

    /// <summary>Creates a new AiUtils API client with default options.</summary>
    public AiUtilsClient(string apiKey) : this(apiKey, new AiUtilsOptions()) { }

    /// <summary>Creates a new AiUtils API client with custom options.</summary>
    public AiUtilsClient(string apiKey, AiUtilsOptions options)
    {
        _transport = new HttpTransport(apiKey, options);

        Chat = new ChatCompletions(_transport);
        Messages = new Messages(_transport);
        Images = new Images(_transport);
        Embeddings = new Embeddings(_transport);
        Generations = new Generations(_transport);
        Models = new Resources.Models(_transport);
        Wallet = new Wallet(_transport);
        Billing = new Billing(_transport);
        Webhooks = new Webhooks(_transport);
        Files = new Files(_transport);
        Tools = new Tools(_transport);
        Batch = new Batch(_transport);
        Teams = new Teams(_transport);
        Usage = new Usage(_transport);
        Referrals = new Referrals(_transport);
        Account = new Account(_transport);
        Vault = new Vault(_transport);
        Rag = new Rag(_transport);
        Audio = new Audio(_transport);
        Quantum = new Quantum(_transport);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _transport.Dispose();
    }
}

using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>A quantum backend offered by the gateway.</summary>
public sealed class QuantumBackend
{
    /// <summary>Backend id, e.g. <c>local</c>, <c>pennylane</c>, <c>braket</c>.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("is_available")]
    public bool IsAvailable { get; set; }

    [JsonPropertyName("cost_model")]
    public QuantumCostModel? CostModel { get; set; }
}

/// <summary>Billing model for a quantum backend. <see cref="Billing"/> is <c>free</c>, <c>paid</c> or <c>disabled</c>.</summary>
public sealed class QuantumCostModel
{
    [JsonPropertyName("billing")]
    public string Billing { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

/// <summary>Response from GET /v1/quantum/backends.</summary>
public sealed class QuantumBackendsResponse
{
    [JsonPropertyName("backends")]
    public List<QuantumBackend> Backends { get; set; } = new();

    [JsonPropertyName("count")]
    public int Count { get; set; }
}

/// <summary>A single gate in a portable quantum circuit.</summary>
public sealed class QuantumGate
{
    /// <summary>Gate type: <c>h</c>, <c>x</c>, <c>rx</c>, <c>ry</c>, <c>rz</c>, <c>cx</c>, <c>zz</c> (or <c>measure</c>).</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>Qubit indices the gate applies to. <c>cx</c>/<c>zz</c> take <c>[control, target]</c>.</summary>
    [JsonPropertyName("targets")]
    public List<int> Targets { get; set; } = new();

    /// <summary>Rotation angle in radians for <c>rx</c>/<c>ry</c>/<c>rz</c>/<c>zz</c>.</summary>
    [JsonPropertyName("angle")]
    public double? Angle { get; set; }
}

/// <summary>Circuit execution result, e.g. measurement counts keyed by bitstring (<c>"00"</c>, <c>"11"</c>).</summary>
public sealed class QuantumResult
{
    [JsonPropertyName("counts")]
    public Dictionary<string, int> Counts { get; set; } = new();
}

/// <summary>Response from POST /v1/quantum/circuits.</summary>
public sealed class QuantumCircuitResponse
{
    [JsonPropertyName("job_id")]
    public string JobId { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("backend")]
    public string? Backend { get; set; }

    [JsonPropertyName("dt_reserved")]
    public double? DtReserved { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double? DtConsumed { get; set; }

    [JsonPropertyName("result")]
    public QuantumResult? Result { get; set; }
}

/// <summary>A submitted circuit job as returned by GET /v1/quantum/circuits/{job_id}.</summary>
public sealed class QuantumCircuitJob
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("backend_id")]
    public string? BackendId { get; set; }

    [JsonPropertyName("problem_type")]
    public string? ProblemType { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("shots")]
    public int? Shots { get; set; }

    [JsonPropertyName("dt_reserved")]
    public double? DtReserved { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double? DtConsumed { get; set; }

    [JsonPropertyName("result")]
    public QuantumResult? Result { get; set; }

    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("completed_at")]
    public string? CompletedAt { get; set; }
}

/// <summary>Response from POST /v1/quantum/anneal (same shape as a circuit response).</summary>
public sealed class QuantumAnnealResponse
{
    [JsonPropertyName("job_id")]
    public string JobId { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("backend")]
    public string? Backend { get; set; }

    [JsonPropertyName("dt_reserved")]
    public double? DtReserved { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double? DtConsumed { get; set; }

    [JsonPropertyName("result")]
    public QuantumResult? Result { get; set; }
}

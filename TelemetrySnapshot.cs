namespace Hyperion.Widget;

public sealed class TelemetrySnapshot
{
    public double CpuUsage { get; init; }
    public double CpuAvailable => 100.0 - CpuUsage;
    public double MemoryUsedPercent { get; init; }
    public double MemoryAvailablePercent => 100.0 - MemoryUsedPercent;
    public double MemoryAvailableGb { get; init; }
    public double MemoryTotalGb { get; init; }
    public double? CpuTemperature { get; init; }
    public double CorruptionIndex { get; init; }
    public TelemetryLevel Level { get; init; }
    public string StatusTitle { get; init; } = string.Empty;
    public string StatusDetail { get; init; } = string.Empty;
}

public enum TelemetryLevel
{
    Nominal,
    Elevated,
    Critical
}

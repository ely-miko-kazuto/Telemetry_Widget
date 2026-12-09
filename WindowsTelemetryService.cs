using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Hyperion.Widget;

public sealed class WindowsTelemetryService : IDisposable
{
    private readonly PerformanceCounter _cpuCounter;

    public WindowsTelemetryService()
    {
        _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
        _ = _cpuCounter.NextValue();
    }

    public TelemetrySnapshot Read()
    {
        var cpuUsage = Clamp(_cpuCounter.NextValue(), 0, 100);

        var memory = GetMemoryStatus();
        var memoryUsedPercent = 100.0 * (memory.TotalPhysical - memory.AvailablePhysical) / memory.TotalPhysical;
        var memoryAvailableGb = memory.AvailablePhysical / 1073741824.0;
        var memoryTotalGb = memory.TotalPhysical / 1073741824.0;

        var corruption = Clamp((cpuUsage * 0.65) + (memoryUsedPercent * 0.35), 0, 100);
        var level = corruption >= 85
            ? TelemetryLevel.Critical
            : corruption >= 55
                ? TelemetryLevel.Elevated
                : TelemetryLevel.Nominal;

        var status = level switch
        {
            TelemetryLevel.Critical => (
                Title: "HERRSCHER SIGNATURE DETECTED",
                Detail: "CRITICAL // PHASE SHIFT UNSTABLE"),
            TelemetryLevel.Elevated => (
                Title: "LOCALIZED HONKAI SURGE",
                Detail: "WARNING // CONTAINMENT DEGRADED"),
            _ => (
                Title: "SECTOR SECURE",
                Detail: "ALL SYSTEMS NOMINAL")
        };

        return new TelemetrySnapshot
        {
            CpuUsage = cpuUsage,
            MemoryUsedPercent = memoryUsedPercent,
            MemoryAvailableGb = memoryAvailableGb,
            MemoryTotalGb = memoryTotalGb,
            CorruptionIndex = corruption,
            Level = level,
            StatusTitle = status.Title,
            StatusDetail = status.Detail
        };
    }

    public void Dispose() => _cpuCounter.Dispose();

    private static double Clamp(double value, double minimum, double maximum)
        => Math.Max(minimum, Math.Min(maximum, value));

    private static MemoryStatus GetMemoryStatus()
    {
        var status = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
        if (!GlobalMemoryStatusEx(ref status))
        {
            throw new InvalidOperationException("Unable to read system memory status.");
        }

        return status;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatus
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatus buffer);
}

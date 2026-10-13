namespace PCMonitor.Api.Models
{
    public class CpuRawData(ulong KernelTime, ulong UserTime, ulong IdleTime)
    {
        public ulong KernelTime { get;} = KernelTime;
        public ulong UserTime { get; } = UserTime;
        public ulong IdleTime { get; } = IdleTime;
    }
}

namespace PCMonitor.Api.DTO_Models
{
    public class PlatformMetricsDTO
    {
        public CpuDTO? Cpu { get; init; }
        public GpuDTO? Gpu { get; init;  }
        public MemoryDTO? Memory { get; init;  }
    }
}

using PCMonitor.Api.DTO_Models;

namespace PCMonitor.Api.Interfaces
{
    public interface IGpuMetricsProvider
    {
        public GpuDTO GetGpuInformation();
    }
}

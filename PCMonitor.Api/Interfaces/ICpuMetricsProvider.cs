using PCMonitor.Api.DTO_Models;

namespace PCMonitor.Api.Interfaces
{
    public interface ICpuMetricsProvider
    {
        public CpuDTO GetAverageCpuLoad();
    }
}

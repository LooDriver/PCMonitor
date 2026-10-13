using PCMonitor.Api.DTO_Models;

namespace PCMonitor.Api.Interfaces
{
    public interface IMemoryMetricsProvider
    {
        public MemoryDTO GetMemoryInformation();

    }
}

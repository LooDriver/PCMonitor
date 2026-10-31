using PCMonitor.Api.DTO_Models;

namespace PCMonitor.Api.Interfaces
{
    public interface IPlatformProvider
    {
        PlatformMetricsDTO GetMetrics();
        List<StorageDTO> GetStorageInformation();
    }
}

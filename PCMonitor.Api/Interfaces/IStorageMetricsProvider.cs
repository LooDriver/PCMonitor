using PCMonitor.Api.DTO_Models;

namespace PCMonitor.Api.Interfaces
{
    public interface IStorageMetricsProvider
    {
        public List<StorageDTO> GetStorageInformation();

    }
}

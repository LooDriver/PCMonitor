using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Providers;

namespace PCMonitor.Core.Hubs
{
    public class MetricsHub : Hub
    {
        private readonly StorageMetricsProvider _storageMetricsProvider;

        public MetricsHub(StorageMetricsProvider storageMetricsProvider)
        {
            _storageMetricsProvider = storageMetricsProvider;
        }
        public async Task<List<StorageDTO>> GetStorage() => _storageMetricsProvider.GetStorageInformation();
    }
}
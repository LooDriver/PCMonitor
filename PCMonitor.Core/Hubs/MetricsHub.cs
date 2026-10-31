using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;

namespace PCMonitor.Core.Hubs
{
    public class MetricsHub : Hub
    {
        private readonly IPlatformProvider _platformProvider;

        public MetricsHub(IPlatformProvider platformProvider)
        {
            _platformProvider = platformProvider;
        }
        public async Task<List<StorageDTO>> GetStorage() => _platformProvider.GetStorageInformation();
    }
}
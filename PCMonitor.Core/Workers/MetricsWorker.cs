using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.Controllers;
using PCMonitor.Core.Hubs;

namespace PCMonitor.Core.Workers
{
    public class MetricsWorker : BackgroundService
    {
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly MemoryMetrics _memInfo;

        public MetricsWorker(IHubContext<MetricsHub> hubContext, MemoryMetrics memoryMetrics)
        {
            _hubContext = hubContext;
            _memInfo = memoryMetrics;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                
                var memory = _memInfo.GetMemoryInformation();

                await _hubContext.Clients.All.SendAsync("ReceiveMemory", memory, stoppingToken);

                await Task.Delay(1000);
            }
        }
    }
}

using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.Interfaces;
using PCMonitor.Core.Hubs;

namespace PCMonitor.Core.Workers
{
    public class MetricsWorker : BackgroundService
    {
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly IPlatformProvider _platformProvider;
        public MetricsWorker(IHubContext<MetricsHub> hubContext, IPlatformProvider platformProvider)
        {
            _hubContext = hubContext;
            _platformProvider = platformProvider;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {

                await _hubContext.Clients.All.SendAsync("ReceiveMetrics", _platformProvider.GetMetrics(), stoppingToken);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}

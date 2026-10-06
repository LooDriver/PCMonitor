using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.Metrics;
using PCMonitor.Core.Hubs;

namespace PCMonitor.Core.Workers
{
    public class MetricsWorker : BackgroundService
    {
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly MemoryMetrics _memInfo;
        private readonly CpuMetrics _cpuInfo;
        private readonly GpuMetrics _gpuInfo;

        public MetricsWorker(IHubContext<MetricsHub> hubContext, MemoryMetrics memoryMetrics, CpuMetrics cpuMetrics, GpuMetrics gpuMetrics)
        {
            _hubContext = hubContext;
            _memInfo = memoryMetrics;
            _cpuInfo = cpuMetrics;
            _gpuInfo = gpuMetrics;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                
                var memory = _memInfo.GetMemoryInformation();

                var cpu = _cpuInfo.GetAverageCpuLoad();

                var gpu = _gpuInfo.GetGpuMetrics();

                await _hubContext.Clients.All.SendAsync("ReceiveMetrics", memory, cpu, gpu, stoppingToken);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}

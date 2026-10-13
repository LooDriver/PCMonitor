using Microsoft.AspNetCore.SignalR;
using PCMonitor.Api.Providers;
using PCMonitor.Core.Hubs;

namespace PCMonitor.Core.Workers
{
    public class MetricsWorker : BackgroundService
    {
        private readonly IHubContext<MetricsHub> _hubContext;
        private readonly MemoryMetricsProvider _memoryProvider;
        private readonly CpuMetricsProvider _cpuProvider;
        private readonly GpuMetricsProvider _gpuProvider;
        public MetricsWorker(IHubContext<MetricsHub> hubContext, MemoryMetricsProvider memoryMetrics, CpuMetricsProvider cpuMetrics, GpuMetricsProvider gpuMetrics)
        {
            _hubContext = hubContext;
            _memoryProvider = memoryMetrics;
            _cpuProvider = cpuMetrics;
            _gpuProvider = gpuMetrics;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                
                var memory = _memoryProvider.GetMemoryInformation();

                var cpu = _cpuProvider.GetAverageCpuLoad();

                var gpu = _gpuProvider.GetGpuInformation();

                await _hubContext.Clients.All.SendAsync("ReceiveMetrics", memory, cpu, gpu, stoppingToken);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}

using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;

namespace PCMonitor.Api.Providers.Linux
{
    public class LinuxPlatformProvider : IPlatformProvider
    {
        private readonly CpuMetricsProvider _cpuMetrics;
        private readonly GpuMetricsProvider _gpuMetrics;
        private readonly MemoryMetricsProvider _memoryMetrics;
        private readonly StorageMetricsProvider _storageMetrics;

        public LinuxPlatformProvider(CpuMetricsProvider cpuMetrics, GpuMetricsProvider gpuMetrics, MemoryMetricsProvider memoryMetrics, StorageMetricsProvider storageMetrics)
        {
            _cpuMetrics = cpuMetrics;
            _gpuMetrics = gpuMetrics;
            _memoryMetrics = memoryMetrics;
            _storageMetrics = storageMetrics;
        }

        public PlatformMetricsDTO GetMetrics()
        {
            return new PlatformMetricsDTO
            {
                Cpu = _cpuMetrics.GetCpuInformation(),
                Gpu = _gpuMetrics.GetGpuInformation(),
                Memory = _memoryMetrics.GetMemoryInformation()
            };
        }

        public List<StorageDTO> GetStorageInformation() => _storageMetrics.GetStorageInformation();
    }
}

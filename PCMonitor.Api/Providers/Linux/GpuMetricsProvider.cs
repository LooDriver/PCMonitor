using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.Providers.Linux
{
    public class GpuMetricsProvider
    {
        public GpuDTO GetGpuInformation()
        {
            return new GpuDTO
            {
                Status = MetricsStatus.Unavailable
            };
        }
    }
}

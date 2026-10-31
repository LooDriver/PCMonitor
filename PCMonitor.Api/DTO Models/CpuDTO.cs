using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.DTO_Models
{
    public class CpuDTO
    {
        public float? Load { get; set; }

        public MetricsStatus Status { get; set; }

    }
}
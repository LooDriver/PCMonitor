using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.DTO_Models
{
    public class MemoryDTO
    {
        public double Total { get; set; }
        public double Available { get; set; }
        public uint Load { get; set; }

        public MetricsStatus Status { get; set; }

    }
}

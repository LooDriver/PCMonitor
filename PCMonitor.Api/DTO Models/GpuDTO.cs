using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Models;

namespace PCMonitor.Api.DTO_Models
{
    public class GpuDTO
    {
        public string? Model { get; set; }
        public float? Temperature { get; set; }
        public float? Load { get; set; }

        public GpuVRAM? VRAM { get; set; }
        public MetricsStatus Status { get; set; }


    }
}

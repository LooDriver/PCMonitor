using PCMonitor.Api.Models;

namespace PCMonitor.Api.DTO_Models
{
    public class GpuDTO
    {
        public string? GPUName { get; set; }
        public float? GPUTemperature { get; set; }
        public float? GPULoad { get; set; }

        public GpuVRAM? GpuVRAM { get; set; }

    }
}

namespace PCMonitor.Api.Models
{
    public class GpuVRAM
    {
        public float? VRAMTotal { get; set; }
        public float? VRAMUsed { get; set; }
        public float? VRAMFree { get; set; }
        public float? VRAMTemperature { get; set; }
        public float? VRAMLoad { get; set; }
    }
}

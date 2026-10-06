namespace PCMonitor.Api.DTO_Models
{
    public class MemoryDTO
    {
        public double TotalMemory { get; set; }
        public double AvailableMemory { get; set; }
        public uint MemoryLoad { get; set; }
    }
}

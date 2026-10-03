namespace PCMonitor.Api.Models
{
    internal class MemoryRawData
    {
        public ulong TotalMemory { get; set; }
        public ulong AvailableMemory { get; set; }
        public uint MemoryLoad { get; set; }


    }
}

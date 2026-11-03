using PCMonitor.Api.Providers.Linux.Interfaces;

namespace PCMonitor.Api.Providers.Linux.Readers
{
    public class ProcMemoryInfoReader : IMemoryInfoReader
    {
        private const string _rawMemoryPath = "/proc/meminfo";

        public string[] RawMemoryData() => File.ReadAllLines(_rawMemoryPath);
    }
}

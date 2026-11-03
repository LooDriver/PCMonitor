using PCMonitor.Api.Providers.Linux.Interfaces;

namespace PCMonitor.Api.Providers.Linux.Readers
{
    public class ProcCpuTicksReader : ICpuTicksReader
    {
        public string[] GetCpuTicks()
        {
            string[] cpuRaw;
            using (StreamReader reader = new StreamReader(File.OpenRead("/proc/stat")))
            {
                cpuRaw = reader.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            }
            return cpuRaw;
        }
    }
}

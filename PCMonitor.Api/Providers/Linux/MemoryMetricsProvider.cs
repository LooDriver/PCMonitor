using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux.Interfaces;

namespace PCMonitor.Api.Providers.Linux
{
    public class MemoryMetricsProvider
    {
        private readonly IMemoryInfoReader _memoryInfoReader;

        const double BytesInGiB = 1024 * 1024 * 1024;

        public MemoryMetricsProvider(IMemoryInfoReader memoryInfoReader)
        {
            _memoryInfoReader = memoryInfoReader;
        }

        /// <summary>
        /// Функция получения полного обьема, доступного и загруженности ОЗУ в Linux
        /// </summary>
        /// <returns>DTO модель ОЗУ</returns>
        public MemoryDTO GetMemoryInformation()
        {
            string[] rawMemoryInfo = _memoryInfoReader.RawMemoryData();
            
            bool hasAvailable = false, hasTotal = false;
            double total = 0, available = 0;

            for (int i = 0; i < rawMemoryInfo.Length; i++)
            {
                string line = rawMemoryInfo[i];

                if (line.IndexOf(':') > 0)
                {
                    string keyName = rawMemoryInfo[i][..rawMemoryInfo[i].IndexOf(':')];

                    switch (keyName.ToLower())
                    {
                        case "memtotal":
                            {
                                if (double.TryParse(ClearString(line), out double totalMemory))
                                {
                                    total = (totalMemory * 1024.0) / BytesInGiB;
                                    hasTotal = true;
                                }
                                break;
                            }
                        case "memavailable":
                            {
                                if (double.TryParse(ClearString(line), out double availableMemory))
                                {
                                    available = (availableMemory * 1024.0) / BytesInGiB;
                                    hasAvailable = true;
                                }
                                break;
                            }
                    }
                }
            }
            if (hasTotal && hasAvailable && total > 0 && available >= 0 && available <= total)
            {
                return new MemoryDTO
                {
                    Total = total,
                    Available = available,
                    Load = (uint)((total - available) / total * 100),
                    Status = MetricsStatus.Available,
                };
            }
            return new MemoryDTO
            {
                Total = total,
                Available = available,
                Load = 0,
                Status = MetricsStatus.Unavailable
            };
        }

        private string ClearString(string text) => text[(text.IndexOf(':') + 1)..].Trim().Split(' ')[0];

    }
}

using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.Providers.Linux
{
    public class MemoryMetricsProvider
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        /// <summary>
        /// Функция получения полный обьем, доступного и загруженности ОЗУ в Linux
        /// </summary>
        /// <returns>DTO модель ОЗУ</returns>
        public MemoryDTO GetMemoryInformation()
        {
            MemoryDTO memoryDTO = new MemoryDTO();
            using (StreamReader reader = new StreamReader(File.OpenRead("/proc/meminfo")))
            {

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string keyName = line.Substring(0, line.IndexOf(':'));

                    switch (keyName.ToLower())
                    {
                        case "memtotal":
                            {
                                if (double.TryParse(ClearString(line), out double totalMemory))
                                {
                                    memoryDTO.Total = (totalMemory * 1024.0) / BytesInGiB;
                                }
                                break;
                            }
                        case "memavailable":
                            {
                                if (double.TryParse(ClearString(line), out double availableMemory))
                                {
                                    memoryDTO.Available = (availableMemory * 1024.0) / BytesInGiB;
                                }
                                break;
                            }
                    }

                    if(memoryDTO.Total != 0 && memoryDTO.Available != 0) { break; }

                }
            }
            memoryDTO.Load = (uint)((memoryDTO.Total - memoryDTO.Available) / memoryDTO.Total * 100);
            memoryDTO.Status = MetricsStatus.Available;
            return memoryDTO;
        }

        private string ClearString(string text) => text[(text.IndexOf(':') + 1)..].Trim().Split(' ')[0];

    }
}

using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.Providers.Linux
{

    public class CpuMetricsProvider
    {
        private ulong[]? _previousTicks;
        public CpuDTO GetCpuInformation()
        {
            ulong[] currentTicks = ConvertToUlongCpuTicks(GetCpuTicks());
            if(_previousTicks == null)
            {
                _previousTicks = currentTicks;
                return new CpuDTO
                {
                    Load = 0,
                    Status = MetricsStatus.Unavailable
                };
            }

            float load = CalculateCpuUsage(_previousTicks, currentTicks);

            _previousTicks = currentTicks;

            return new CpuDTO
            {
                Load = load,
                Status = MetricsStatus.Available
            };

        }

        private string[] GetCpuTicks()
        {
            string[] cpuRaw;
            using (StreamReader reader = new StreamReader(File.OpenRead("/proc/stat")))
            {
                cpuRaw = reader.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            }
            return cpuRaw;


        }

        private ulong[] ConvertToUlongCpuTicks(string[] ticksRaw)
        {
            ulong[] convertedTicks = ticksRaw.Skip(1).Select(ulong.Parse).ToArray();
            return convertedTicks;
        }
        
        private float CalculateCpuUsage(ulong[] firstTicks, ulong[] secondTicks)
        {
            ulong total1 = 0;
            ulong total2 = 0;

            for (int i = 0; i <= 7; i++)
            {
                total1 += firstTicks[i];
                total2 += secondTicks[i];
            }

            ulong deltaTotal = total2 - total1;
            ulong deltaIdle = secondTicks[3] - firstTicks[3];

            float load = (float)(deltaTotal - deltaIdle)
                          / deltaTotal * 100;

            return load;
        }
    }
}
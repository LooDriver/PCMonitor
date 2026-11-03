using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux.Interfaces;

namespace PCMonitor.Api.Providers.Linux
{

    public class CpuMetricsProvider
    {
        private readonly ICpuTicksReader _cpuTicksReader;

        private ulong[]? _previousTicks;

        public CpuMetricsProvider(ICpuTicksReader cpuTicksReader)
        {
            _cpuTicksReader = cpuTicksReader;
        }

        public CpuDTO GetCpuInformation()
        {
            if (!TryConvertToUlongCpuTicks(_cpuTicksReader.GetCpuTicks(), out ulong[] currentTicks))
            {
                return new CpuDTO
                {
                    Load = 0,
                    Status = MetricsStatus.Unavailable
                };
            }

            if (_previousTicks == null)
            {
                _previousTicks = currentTicks;

                return new CpuDTO
                {
                    Load = 0,
                    Status = MetricsStatus.Unavailable
                };
            }

            if (!TryCalculateCpuUsage(_previousTicks, currentTicks, out float load))
            {
                return new CpuDTO
                {
                    Load = 0,
                    Status = MetricsStatus.Unavailable
                };
            }

            _previousTicks = currentTicks;

            return new CpuDTO
            {
                Load = load,
                Status = MetricsStatus.Available
            };
        }
        private bool TryConvertToUlongCpuTicks(string[] ticksRaw, out ulong[] ticks)
        {
            ticks = Array.Empty<ulong>();

            if (ticksRaw.Length < 9)
                return false;

            ticks = new ulong[ticksRaw.Length - 1];

            for (int i = 1; i < ticksRaw.Length; i++)
            {
                if (!ulong.TryParse(ticksRaw[i], out ulong tick))
                {
                    ticks = Array.Empty<ulong>();
                    return false;
                }

                ticks[i - 1] = tick;
            }

            return true;
        }

        private bool TryCalculateCpuUsage(ulong[] firstTicks, ulong[] secondTicks, out float load)
        {
            load = 0;

            ulong total1 = 0;
            ulong total2 = 0;

            for (int i = 0; i < 8; i++)
            {
                if (secondTicks[i] < firstTicks[i])
                    return false;

                total1 += firstTicks[i];
                total2 += secondTicks[i];
            }

            ulong deltaTotal = total2 - total1;
            ulong deltaIdle = secondTicks[3] - firstTicks[3];

            if (deltaTotal == 0)
            {
                load = 0;
                return true;
            }

            if (deltaIdle > deltaTotal)
                return false;

            load = (float)(deltaTotal - deltaIdle) / deltaTotal * 100;

            return true;
        }
    }
}
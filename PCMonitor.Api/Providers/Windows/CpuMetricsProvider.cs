using LibreHardwareMonitor.Hardware;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.Providers.Windows
{

    public class CpuMetricsProvider : ICpuMetricsProvider
    {
        private readonly Computer _computer = new Computer { IsCpuEnabled = true };
        public CpuDTO GetAverageCpuLoad()
        {
            _computer.Open();
            var cpuInfo = _computer.Hardware.First(cpu => cpu.HardwareType == HardwareType.Cpu);
            cpuInfo.Update();
            if (cpuInfo != null)
            {
                return new CpuDTO
                {
                    Load = (cpuInfo.Sensors.FirstOrDefault(load => load.SensorType == SensorType.Load && load.Name == "CPU Total").Value ?? 0),
                    Status = MetricsStatus.Available
                };
            }
            return new CpuDTO
            {
                Load = 0,
                Status = MetricsStatus.Unavailable
            };
        }
    }
}

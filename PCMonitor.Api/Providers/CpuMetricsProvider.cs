using LibreHardwareMonitor.Hardware;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;

namespace PCMonitor.Api.Providers
{

    public class CpuMetricsProvider : ICpuMetricsProvider
    {
        private readonly Computer _computer = new Computer { IsCpuEnabled = true };
        public CpuDTO GetAverageCpuLoad()
        {
            _computer.Open();
            var cpuInfo = _computer.Hardware.First(cpu => cpu.HardwareType == HardwareType.Cpu);
            cpuInfo.Update();
            return new CpuDTO
            {
                CPULoad = (cpuInfo.Sensors.FirstOrDefault(load => load.SensorType == SensorType.Load && load.Name == "CPU Total").Value ?? 0),
                CPUFrequency = (cpuInfo.Sensors.FirstOrDefault(freq => freq.SensorType == SensorType.Clock && freq.Name == "Cores (Average)").Value ?? 0),
                CPUTemperature = (cpuInfo.Sensors.FirstOrDefault(temperature => temperature.SensorType == SensorType.Temperature && temperature.Name == "Core (Tctl/Tdie)").Value ?? 0),
            };
        }
    }
}

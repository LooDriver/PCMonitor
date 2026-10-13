using LibreHardwareMonitor.Hardware;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;
using PCMonitor.Api.Models;

namespace PCMonitor.Api.Providers
{
    public class GpuMetricsProvider : IGpuMetricsProvider
    {
        private readonly Computer _computer = new Computer { IsGpuEnabled = true };
       
        /// <summary>
        /// Функция которая собирает метрики о видеокарте
        /// </summary>
        /// <returns>Обьект класса GpuDTO</returns>
        public GpuDTO GetGpuInformation()
        {
            _computer.Open();
            var gpuInfo = _computer.Hardware.First(hardware => hardware.HardwareType == HardwareType.GpuNvidia);
            gpuInfo.Update();
            return new GpuDTO
            {
                GPUName = gpuInfo.Name,
                GPULoad = (gpuInfo.Sensors.FirstOrDefault(load => load.SensorType == SensorType.Load && load.Name == "GPU Core").Value ?? 0),
                GPUTemperature = (gpuInfo.Sensors.FirstOrDefault(temperature => temperature.SensorType == SensorType.Temperature && temperature.Name == "GPU Core").Value ?? 0),
                GpuVRAM = new GpuVRAM
                {
                    VRAMFree = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Free").Value ?? 0),
                    VRAMUsed = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Used").Value ?? 0),
                    VRAMTotal = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Total").Value ?? 0),
                    VRAMLoad = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.Load && vramFree.Name == "GPU Memory")?.Value ?? 0),
                    VRAMTemperature = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.Temperature && vramFree.Name == "GPU Memory Junction").Value ?? 0)
                }
            };
        }
    }
}

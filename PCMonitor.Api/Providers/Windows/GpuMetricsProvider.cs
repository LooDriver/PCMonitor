using LibreHardwareMonitor.Hardware;
using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Interfaces;
using PCMonitor.Api.Models;

namespace PCMonitor.Api.Providers.Windows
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
            if(gpuInfo == null)
            {
                return new GpuDTO
                {
                    Model = "Неподдерживается",
                    Load = 0,
                    Temperature = 0,
                    VRAM = new GpuVRAM
                    {
                        VRAMFree = 0,
                        VRAMUsed = 0,
                        VRAMTotal = 0,
                        VRAMLoad = 0,
                        VRAMTemperature = 0,
                    },
                    Status = MetricsStatus.Unavailable

                };
            }
            return new GpuDTO
            {
                Model = gpuInfo.Name,
                Load = (gpuInfo.Sensors.FirstOrDefault(load => load.SensorType == SensorType.Load && load.Name == "GPU Core").Value ?? 0),
                Temperature= (gpuInfo.Sensors.FirstOrDefault(temperature => temperature.SensorType == SensorType.Temperature && temperature.Name == "GPU Core").Value ?? 0),
                VRAM = new GpuVRAM
                {
                    VRAMFree = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Free").Value ?? 0),
                    VRAMUsed = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Used").Value ?? 0),
                    VRAMTotal = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.SmallData && vramFree.Name == "GPU Memory Total").Value ?? 0),
                    VRAMLoad = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.Load && vramFree.Name == "GPU Memory")?.Value ?? 0),
                    VRAMTemperature = (gpuInfo.Sensors.FirstOrDefault(vramFree => vramFree.SensorType == SensorType.Temperature && vramFree.Name == "GPU Memory Junction").Value ?? 0)
                },
                Status = MetricsStatus.Available
            };
        }
    }
}

import { setTextContent, setProgressBar } from '../Utils/additionalUtils';
export function setupGpuElements(gpu) {
    setTextContent(document.getElementById("gpuName"), `${gpu.gpuName}`);
    setTextContent(document.getElementById("gpuLoad"), `${gpu.gpuLoad}`);
    setTextContent(document.getElementById("gpuTemperature"), `${Math.round(gpu.gpuTemperature)}`);
    setTextContent(document.getElementById("vramFree"), `${gpu.gpuVRAM.vramFree}`);
    setTextContent(document.getElementById("vramLoad"), `${Math.round(gpu.gpuVRAM.vramLoad)}`);
    setTextContent(document.getElementById("vramTemperature"), `${gpu.gpuVRAM.vramTemperature}`);
    setTextContent(document.getElementById("vramUsed"), `${gpu.gpuVRAM.vramUsed} GB`);
    setTextContent(document.getElementById("vramTotal"), `${gpu.gpuVRAM.vramTotal}`);
    setProgressBar(document.getElementById("vramProgress"), gpu.gpuVRAM.vramLoad);
}

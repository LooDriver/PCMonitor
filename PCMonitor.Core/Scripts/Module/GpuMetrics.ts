import { setTextContent, setProgressBar } from '../Utils/additionalUtils';

export interface GpuDTO {
    gpuName: string,
    gpuTemperature: number,
    gpuLoad: number,
    gpuVRAM: gpuVram
}
interface gpuVram {
    vramFree: number,
    vramUsed: number,
    vramTotal: number,
    vramTemperature: number,
    vramLoad: number
}


export function setupGpuElements(gpu: GpuDTO) {
    setTextContent(document.getElementById("gpuName") as HTMLElement, `${gpu.gpuName}`);
    setTextContent(document.getElementById("gpuLoad") as HTMLElement, `${gpu.gpuLoad}`);
    setTextContent(document.getElementById("gpuTemperature") as HTMLElement, `${Math.round(gpu.gpuTemperature)}`);
    setTextContent(document.getElementById("vramFree") as HTMLElement, `${gpu.gpuVRAM.vramFree}`);
    setTextContent(document.getElementById("vramLoad") as HTMLElement, `${Math.round(gpu.gpuVRAM.vramLoad)}`);
    setTextContent(document.getElementById("vramTemperature") as HTMLElement, `${gpu.gpuVRAM.vramTemperature}`);
    setTextContent(document.getElementById("vramUsed") as HTMLElement, `${gpu.gpuVRAM.vramUsed} GB`);
    setTextContent(document.getElementById("vramTotal") as HTMLElement, `${gpu.gpuVRAM.vramTotal}`);
    setProgressBar(document.getElementById("vramProgress") as HTMLElement, gpu.gpuVRAM.vramLoad);
}
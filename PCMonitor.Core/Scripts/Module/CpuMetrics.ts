import { setTextContent } from '../Utils/additionalUtils'

export interface CpuDTO {
    cpuLoad:number
}

export function setCpuElements(cpu: CpuDTO) {
    setTextContent(document.getElementById("pCpu") as HTMLElement, `${cpu.cpuLoad}%`);
}
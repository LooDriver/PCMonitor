import { setTextContent } from '../Utils/additionalUtils';
export function setupCpuElements(cpu) {
    setTextContent(document.getElementById("pCpu"), `${cpu.cpuLoad}%`);
}

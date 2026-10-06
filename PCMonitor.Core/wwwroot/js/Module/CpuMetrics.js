import { setTextContent } from '../Utils/additionalUtils';
export function setCpuElements(cpu) {
    setTextContent(document.getElementById("pCpu"), `${cpu.cpuLoad}%`);
}

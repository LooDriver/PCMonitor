import { setTextContent, setProgressBar } from '../Utils/additionalUtils';

export interface MemoryDTO {
    totalMemory: number,
    availableMemory: number,
    memoryLoad: number
}

export function setupMemoryElements(memory: MemoryDTO) {
    setTextContent(document.getElementById("memoryUsed") as HTMLElement, Math.round((memory.totalMemory - memory.availableMemory) * 10) / 10);
    setTextContent(document.getElementById("memoryTotal") as HTMLElement, memory.totalMemory);
    setProgressBar(document.getElementById("memoryLoad") as HTMLElement, memory.memoryLoad);
}
import { setTextContent } from '../Utils/additionalUtils';

export interface MemoryDTO {
    totalMemory: number,
    availableMemory: number,
    memoryLoad: number
}

export function setMemoryElements(memory: MemoryDTO) {
    setTextContent(document.getElementById("pAvailable") as HTMLElement, memory.availableMemory);
    setTextContent(document.getElementById("pTotal") as HTMLElement, memory.totalMemory);
    setTextContent(document.getElementById("pUsed") as HTMLElement, `${memory.memoryLoad}%`);
}
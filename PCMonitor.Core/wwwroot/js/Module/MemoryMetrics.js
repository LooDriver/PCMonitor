import { setTextContent } from '../Utils/additionalUtils';
export function setMemoryElements(memory) {
    setTextContent(document.getElementById("pAvailable"), memory.availableMemory);
    setTextContent(document.getElementById("pTotal"), memory.totalMemory);
    setTextContent(document.getElementById("pUsed"), `${memory.memoryLoad}%`);
}

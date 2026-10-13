import { setTextContent, setProgressBar } from '../Utils/additionalUtils';
export function setupMemoryElements(memory) {
    setTextContent(document.getElementById("memoryUsed"), Math.round((memory.totalMemory - memory.availableMemory) * 10) / 10);
    setTextContent(document.getElementById("memoryTotal"), memory.totalMemory);
    setProgressBar(document.getElementById("memoryLoad"), memory.memoryLoad);
}

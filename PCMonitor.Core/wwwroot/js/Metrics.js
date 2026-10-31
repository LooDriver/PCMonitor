import { MetricsStatus } from "./DTO/MetricsDTO";
import { setTextContent, setProgressBar } from "./Utils/additionalUtils";
export function updateMetrics(metrics) {
    updateCpuMetrics(metrics.cpu);
    updateGpuMetrics(metrics.gpu);
    updateMemoryMetrics(metrics.memory);
}
export function updateStorageMetrics(storage) {
    createCardStorage(storage);
}
function updateMetricStatus(metric, status, message) {
    const element = document.querySelector(`[data-metric-status="${metric}"]`);
    if (!element)
        return;
    element.classList.remove("metric-state--loading", "metric-state--available", "metric-state--unavailable", "metric-state--error");
    switch (status) {
        case MetricsStatus.Available:
            element.classList.add("metric-state--available");
            element.textContent = "Доступно";
            break;
        case MetricsStatus.Unavailable:
            element.classList.add("metric-state--unavailable");
            element.textContent = message !== null && message !== void 0 ? message : "Недоступно";
            break;
        case "Error":
            element.classList.add("metric-state--error");
            element.textContent = message !== null && message !== void 0 ? message : "Ошибка";
            break;
        default:
            element.classList.add("metric-state--loading");
            element.textContent = "Ожидание данных";
            break;
    }
}
function showUnavailableValue(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.textContent = "—";
        element.classList.add("metric-value--unavailable");
    }
}
function showAvailableValue(elementId) {
    const element = document.getElementById(elementId);
    element === null || element === void 0 ? void 0 : element.classList.remove("metric-value--unavailable");
    return element;
}
function updateCpuMetrics(cpu) {
    updateMetricStatus("cpu", cpu.status);
    if (cpu.status === MetricsStatus.Available) {
        const value = showAvailableValue("pCpu");
        setTextContent(value, `${cpu.load.toFixed(2)}%`);
    }
    else {
        showUnavailableValue("pCpu");
    }
}
function updateGpuMetrics(gpu) {
    updateMetricStatus("gpu-load", gpu.status);
    updateMetricStatus("gpu-temperature", gpu.status);
    updateMetricStatus("vram", gpu.status);
    if (gpu.status === MetricsStatus.Available) {
        setTextContent(showAvailableValue("gpuName"), gpu.model);
        setTextContent(showAvailableValue("gpuLoad"), `${gpu.load}`);
        setTextContent(showAvailableValue("gpuTemperature"), `${Math.round(gpu.temperature)}`);
        setTextContent(showAvailableValue("vramFree"), `${gpu.vram.vramFree}`);
        setTextContent(showAvailableValue("vramLoad"), `${Math.round(gpu.vram.vramLoad)}`);
        setTextContent(showAvailableValue("vramTemperature"), `${gpu.vram.vramTemperature}`);
        setTextContent(showAvailableValue("vramUsed"), `${gpu.vram.vramUsed}`);
        setTextContent(showAvailableValue("vramTotal"), `${gpu.vram.vramTotal}`);
        setProgressBar(document.getElementById("vramProgress"), gpu.vram.vramLoad);
    }
    else {
        setTextContent(document.getElementById("gpuName"), "Данные видеокарты недоступны");
        [
            "gpuLoad",
            "gpuTemperature",
            "vramFree",
            "vramLoad",
            "vramTemperature",
            "vramUsed",
            "vramTotal"
        ].forEach(showUnavailableValue);
        setProgressBar(document.getElementById("vramProgress"), 0);
    }
}
function updateMemoryMetrics(memory) {
    updateMetricStatus("memory", memory.status);
    if (memory.status === MetricsStatus.Available) {
        const usedElement = showAvailableValue("memoryUsed");
        const totalElement = showAvailableValue("memoryTotal");
        setTextContent(usedElement, Math.round((memory.total - memory.available) * 10) / 10);
        setTextContent(totalElement, memory.total.toFixed(2));
        setProgressBar(document.getElementById("memoryLoad"), memory.load);
    }
    else {
        showUnavailableValue("memoryUsed");
        showUnavailableValue("memoryTotal");
        setProgressBar(document.getElementById("memoryLoad"), 0);
    }
}
function createCardStorage(storage) {
    const template = document.getElementById("storageCardTemplate");
    const storageList = document.getElementById("storageList");
    if (!template || !storageList)
        return;
    storageList.replaceChildren();
    const availableStorage = storage.filter(item => item.status === MetricsStatus.Available);
    if (availableStorage.length === 0) {
        const message = document.createElement("div");
        message.className = "col-12";
        const unavailable = storage.length > 0;
        message.innerHTML = `
            <div class="metric-empty-state">
                <span class="metric-empty-state__icon">${unavailable ? "!" : "…"}</span>
                <div>
                    <div class="metric-empty-state__title">
                        ${unavailable ? "Информация о накопителях недоступна" : "Накопители не обнаружены"}
                    </div>
                    <p>
                        ${unavailable
            ? "Не удалось получить данные ни об одном накопителе."
            : "Система не вернула список доступных накопителей."}
                    </p>
                </div>
            </div>`;
        storageList.appendChild(message);
        return;
    }
    for (const item of availableStorage) {
        const card = template.content.cloneNode(true);
        card.querySelector(".storage-model").textContent =
            item.model || "Модель не определена";
        card.querySelector(".storage-volume").textContent =
            item.logicalDrive;
        card.querySelector(".storage-total-size").textContent =
            `${item.totalSize.toFixed(2)} GiB`;
        card.querySelector(".storage-used").textContent =
            `${item.usedSpace.toFixed(2)} GiB`;
        card.querySelector(".storage-free").textContent =
            `${item.availableSpace.toFixed(2)} GiB`;
        storageList.appendChild(card);
    }
}

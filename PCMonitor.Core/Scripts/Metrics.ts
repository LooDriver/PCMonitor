import {
    PlatformMetricsDTO,
    CpuDTO,
    GpuDTO,
    MemoryDTO,
    StorageDTO,
    MetricsStatus
} from "./DTO/MetricsDTO";

import { setTextContent, setProgressBar } from "./Utils/additionalUtils";

export function updateMetrics(metrics: PlatformMetricsDTO): void {
    updateCpuMetrics(metrics.cpu);
    updateGpuMetrics(metrics.gpu);
    updateMemoryMetrics(metrics.memory);
}

export function updateStorageMetrics(storage: StorageDTO[]): void {
    createCardStorage(storage);
}

function updateMetricStatus(
    metric: string,
    status: MetricsStatus | "Error",
    message?: string
): void {
    const element = document.querySelector<HTMLElement>(
        `[data-metric-status="${metric}"]`
    );

    if (!element) return;

    element.classList.remove(
        "metric-state--loading",
        "metric-state--available",
        "metric-state--unavailable",
        "metric-state--error"
    );

    switch (status) {
        case MetricsStatus.Available:
            element.classList.add("metric-state--available");
            element.textContent = "Доступно";
            break;

        case MetricsStatus.Unavailable:
            element.classList.add("metric-state--unavailable");
            element.textContent = message ?? "Недоступно";
            break;

        case "Error":
            element.classList.add("metric-state--error");
            element.textContent = message ?? "Ошибка";
            break;

        default:
            element.classList.add("metric-state--loading");
            element.textContent = "Ожидание данных";
            break;
    }
}

function showUnavailableValue(elementId: string): void {
    const element = document.getElementById(elementId);
    if (element) {
        element.textContent = "—";
        element.classList.add("metric-value--unavailable");
    }
}

function showAvailableValue(elementId: string): HTMLElement | null {
    const element = document.getElementById(elementId);
    element?.classList.remove("metric-value--unavailable");
    return element;
}

function updateCpuMetrics(cpu: CpuDTO): void {
    updateMetricStatus("cpu", cpu.status);

    if (cpu.status === MetricsStatus.Available) {
        const value = showAvailableValue("pCpu");
        setTextContent(value as HTMLElement, `${cpu.load.toFixed(2)}%`);
    } else {
        showUnavailableValue("pCpu");
    }
}

function updateGpuMetrics(gpu: GpuDTO): void {
    updateMetricStatus("gpu-load", gpu.status);
    updateMetricStatus("gpu-temperature", gpu.status);
    updateMetricStatus("vram", gpu.status);

    if (gpu.status === MetricsStatus.Available) {
        setTextContent(showAvailableValue("gpuName") as HTMLElement, gpu.model);
        setTextContent(showAvailableValue("gpuLoad") as HTMLElement, `${gpu.load}`);
        setTextContent(showAvailableValue("gpuTemperature") as HTMLElement, `${Math.round(gpu.temperature)}`);
        setTextContent(showAvailableValue("vramFree") as HTMLElement, `${gpu.vram.vramFree}`);
        setTextContent(showAvailableValue("vramLoad") as HTMLElement, `${Math.round(gpu.vram.vramLoad)}`);
        setTextContent(showAvailableValue("vramTemperature") as HTMLElement, `${gpu.vram.vramTemperature}`);
        setTextContent(showAvailableValue("vramUsed") as HTMLElement, `${gpu.vram.vramUsed}`);
        setTextContent(showAvailableValue("vramTotal") as HTMLElement, `${gpu.vram.vramTotal}`);
        setProgressBar(document.getElementById("vramProgress") as HTMLElement, gpu.vram.vramLoad);
    } else {
        setTextContent(document.getElementById("gpuName") as HTMLElement, "Данные видеокарты недоступны");

        [
            "gpuLoad",
            "gpuTemperature",
            "vramFree",
            "vramLoad",
            "vramTemperature",
            "vramUsed",
            "vramTotal"
        ].forEach(showUnavailableValue);

        setProgressBar(document.getElementById("vramProgress") as HTMLElement, 0);
    }
}

function updateMemoryMetrics(memory: MemoryDTO): void {
    updateMetricStatus("memory", memory.status);

    if (memory.status === MetricsStatus.Available) {
        const usedElement = showAvailableValue("memoryUsed");
        const totalElement = showAvailableValue("memoryTotal");

        setTextContent(
            usedElement as HTMLElement,
            Math.round((memory.total - memory.available) * 10) / 10
        );
        setTextContent(totalElement as HTMLElement, memory.total.toFixed(2));
        setProgressBar(document.getElementById("memoryLoad") as HTMLElement, memory.load);
    } else {
        showUnavailableValue("memoryUsed");
        showUnavailableValue("memoryTotal");
        setProgressBar(document.getElementById("memoryLoad") as HTMLElement, 0);
    }
}

function createCardStorage(storage: StorageDTO[]): void {
    const template = document.getElementById("storageCardTemplate") as HTMLTemplateElement;
    const storageList = document.getElementById("storageList") as HTMLElement;

    if (!template || !storageList) return;

    storageList.replaceChildren();

    const availableStorage = storage.filter(
        item => item.status === MetricsStatus.Available
    );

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
        const card = template.content.cloneNode(true) as DocumentFragment;

        card.querySelector<HTMLElement>(".storage-model")!.textContent =
            item.model || "Модель не определена";
        card.querySelector<HTMLElement>(".storage-volume")!.textContent =
            item.logicalDrive;
        card.querySelector<HTMLElement>(".storage-total-size")!.textContent =
            `${item.totalSize.toFixed(2)} GiB`;
        card.querySelector<HTMLElement>(".storage-used")!.textContent =
            `${item.usedSpace.toFixed(2)} GiB`;
        card.querySelector<HTMLElement>(".storage-free")!.textContent =
            `${item.availableSpace.toFixed(2)} GiB`;

        storageList.appendChild(card);
    }
}

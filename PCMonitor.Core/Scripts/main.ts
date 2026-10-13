import { MemoryDTO, setupMemoryElements } from './Module/MemoryMetrics';
import { CpuDTO, setupCpuElements } from './Module/CpuMetrics';
import { GpuDTO, setupGpuElements } from './Module/GpuMetrics';
import { StorageDTO, setupStorageElements } from './Module/StorageMetrics';

declare const signalR: typeof import("@microsoft/signalr");

const connection = new signalR.HubConnectionBuilder().withUrl("/metrics").build();


document.addEventListener('DOMContentLoaded', async () => {
    connection.on("ReceiveMetrics", (memory: MemoryDTO, cpu: CpuDTO, gpu: GpuDTO) => {
        setupMemoryElements(memory);
        setupCpuElements(cpu);
        setupGpuElements(gpu);
    });

    try {
        await connection.start();

        setupStorageElements(await connection.invoke<StorageDTO[]>("GetStorage"));
    }
    catch (err) { console.error(err); }
});


document.addEventListener('click', async (event: MouseEvent) => {
    const target = (event.target as HTMLElement).closest<HTMLElement>('#refreshStorage');
    if (!target) return;
    setupStorageElements(await connection.invoke<StorageDTO[]>("GetStorage"));
});

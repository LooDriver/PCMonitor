import { MemoryDTO, setMemoryElements } from './Module/MemoryMetrics';
import { CpuDTO, setCpuElements } from './Module/CpuMetrics';
import { GpuDTO, setGpuElements } from './Module/GpuMetrics';

declare const signalR: typeof import("@microsoft/signalr");

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/metrics")
    .build();


document.addEventListener('DOMContentLoaded', () => {
    connection.on("ReceiveMetrics", (memory: MemoryDTO, cpu: CpuDTO, gpu: GpuDTO) => {
        setMemoryElements(memory);
        setCpuElements(cpu);
        setGpuElements(gpu);
    });

    connection.start()
        .catch(err => console.error(err));
});

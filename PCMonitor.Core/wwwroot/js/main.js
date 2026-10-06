import { setMemoryElements } from './Module/MemoryMetrics';
import { setCpuElements } from './Module/CpuMetrics';
import { setGpuElements } from './Module/GpuMetrics';
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/metrics")
    .build();
document.addEventListener('DOMContentLoaded', () => {
    connection.on("ReceiveMetrics", (memory, cpu, gpu) => {
        setMemoryElements(memory);
        setCpuElements(cpu);
        setGpuElements(gpu);
    });
    connection.start()
        .catch(err => console.error(err));
});

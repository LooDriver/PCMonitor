import { PlatformMetricsDTO, StorageDTO } from './DTO/MetricsDTO';
import { updateMetrics, updateStorageMetrics } from './Metrics';

declare const signalR: typeof import("@microsoft/signalr");

const connection = new signalR.HubConnectionBuilder().withUrl("/metrics").build();


document.addEventListener('DOMContentLoaded', async () => {
    connection.on("ReceiveMetrics", (data: PlatformMetricsDTO) => {
        updateMetrics(data);
    });

    try {
        await connection.start();

        updateStorageMetrics(await connection.invoke<StorageDTO[]>("GetStorage"));
    }
    catch (err) { console.error(err); }
});


document.addEventListener('click', async (event: MouseEvent) => {
    const target = (event.target as HTMLElement).closest<HTMLElement>('#refreshStorage');
    if (!target) return;
    updateStorageMetrics(await connection.invoke<StorageDTO[]>("GetStorage"));
});

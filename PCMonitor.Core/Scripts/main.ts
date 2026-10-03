declare const signalR: typeof import("@microsoft/signalr");

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/metrics")
    .build();


document.addEventListener('DOMContentLoaded', () => {
    connection.on("ReceiveMemory", (mem: string) => {
        const memInfo = mem.split('|');
        const available = document.getElementById('pAvailableMem');
        const total = document.getElementById('pTotalMem');
        const loadPercent = document.getElementById('pUsedPercent');

        if (available && total && loadPercent) {
            available.textContent = memInfo[0];
            total.textContent = memInfo[1];
            loadPercent.textContent = memInfo[2];
        }
    });

    connection.start()
        .catch(err => console.error(err));
});

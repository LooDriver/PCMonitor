declare const signalR: typeof import("@microsoft/signalr");

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/metrics")
    .build();


document.addEventListener('DOMContentLoaded', () => {
    connection.on("ReceiveMemory", (mem: string) => {
        const data = JSON.parse(mem);

        const availableMemory = document.getElementById("pAvailable");
        const totalMemory = document.getElementById("pTotal");
        const usedMemory = document.getElementById("pUsed");

        if (availableMemory) {
            availableMemory.textContent = data.AvailableMemory;
        }

        if (totalMemory) {
            totalMemory.textContent = data.TotalMemory;
        }

        if (usedMemory) {
            usedMemory.textContent = data.MemoryLoad;
        }
    });

    connection.start()
        .catch(err => console.error(err));
});

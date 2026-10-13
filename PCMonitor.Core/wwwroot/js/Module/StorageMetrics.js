export function setupStorageElements(storage) {
    createCardStorage(storage);
}
function createCardStorage(storage) {
    const template = document.getElementById("storageCardTemplate");
    const storageList = document.getElementById("storageList");
    if (storage.length < 0) {
        return;
    }
    storageList.replaceChildren();
    for (var item of storage) {
        const card = template.content.cloneNode(true);
        card.querySelector(".storage-model").textContent = item.model;
        card.querySelector(".storage-volume").textContent = item.logicalDrive;
        card.querySelector(".storage-total-size").textContent = `${item.totalSize} GiB`;
        card.querySelector(".storage-used").textContent = `${item.usedSpace} GiB`;
        card.querySelector(".storage-free").textContent = `${item.availableSpace} GiB`;
        storageList.appendChild(card);
    }
}

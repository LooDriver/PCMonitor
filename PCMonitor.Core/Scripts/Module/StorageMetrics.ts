export interface StorageDTO {
    model: string,
    logicalDrive: string,
    totalSize: number,
    usedSpace: number,
    availableSpace:number
}

export function setupStorageElements(storage: StorageDTO[]) {
    createCardStorage(storage);
}

function createCardStorage(storage:StorageDTO[]) {
    const template = document.getElementById("storageCardTemplate") as HTMLTemplateElement;
    const storageList = document.getElementById("storageList") as HTMLElement;
    if (storage.length < 0) { return; }
    storageList.replaceChildren();
    for (var item of storage) {
        const card = template.content.cloneNode(true) as DocumentFragment;

        card.querySelector(".storage-model")!.textContent = item.model;
        card.querySelector(".storage-volume")!.textContent = item.logicalDrive;
        card.querySelector(".storage-total-size")!.textContent = `${item.totalSize} GiB`
        card.querySelector(".storage-used")!.textContent = `${item.usedSpace} GiB`
        card.querySelector(".storage-free")!.textContent = `${item.availableSpace} GiB`

        storageList.appendChild(card);

    }
}
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { setupMemoryElements } from './Module/MemoryMetrics';
import { setupCpuElements } from './Module/CpuMetrics';
import { setupGpuElements } from './Module/GpuMetrics';
import { setupStorageElements } from './Module/StorageMetrics';
const connection = new signalR.HubConnectionBuilder().withUrl("/metrics").build();
document.addEventListener('DOMContentLoaded', () => __awaiter(void 0, void 0, void 0, function* () {
    connection.on("ReceiveMetrics", (memory, cpu, gpu) => {
        setupMemoryElements(memory);
        setupCpuElements(cpu);
        setupGpuElements(gpu);
    });
    try {
        yield connection.start();
        setupStorageElements(yield connection.invoke("GetStorage"));
    }
    catch (err) {
        console.error(err);
    }
}));
document.addEventListener('click', (event) => __awaiter(void 0, void 0, void 0, function* () {
    const target = event.target.closest('#refreshStorage');
    if (!target)
        return;
    setupStorageElements(yield connection.invoke("GetStorage"));
}));

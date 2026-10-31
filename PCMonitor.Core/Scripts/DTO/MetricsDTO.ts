export interface CpuDTO {
    load: number,
    frequency: number,
    temperature: number,
    status: MetricsStatus
}

export interface GpuDTO {
    model: string,
    temperature: number,
    load: number,
    vram: gpuVram
    status: MetricsStatus
}
interface gpuVram {
    vramFree: number,
    vramUsed: number,
    vramTotal: number,
    vramTemperature: number,
    vramLoad: number
}

export interface MemoryDTO {
    total: number,
    available: number,
    load: number
    status: MetricsStatus
}

export interface StorageDTO {
    model: string,
    logicalDrive: string,
    totalSize: number,
    usedSpace: number,
    availableSpace: number
    status: MetricsStatus
}

export interface PlatformMetricsDTO {
    cpu: CpuDTO,
    gpu: GpuDTO,
    memory: MemoryDTO,
    storage: StorageDTO
}

export enum MetricsStatus {
    Available = "Available",
    Unavailable = "Unavailable"
}
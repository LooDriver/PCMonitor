using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Providers.Linux.Readers.Structures;

namespace PCMonitor.Api.Providers.Linux
{
    public class StorageMetricsProvider
    {
        private readonly IStorageInfoReader _storageReader;

        public StorageMetricsProvider(IStorageInfoReader storageReader)
        {
            _storageReader = storageReader;
        }
        const double BytesInGiB = 1024 * 1024 * 1024;
        public List<StorageDTO> GetStorageInformation() => CalculateTotalSpace();

        private List<StorageDTO> CalculateTotalSpace()
        {
            List<StorageDTO> storageInfo = new List<StorageDTO>();
            foreach (var item in _storageReader.GetDevicesModels())
            {
                if (_storageReader.TryGetFileSystemStats(item.MountPoint, out StatvfsBuffer buffer))
                {
                    double total = (double)buffer.f_blocks * buffer.f_frsize;
                    double free = (double)buffer.f_bfree * buffer.f_frsize;
                    double available = (double)buffer.f_bavail * buffer.f_frsize;
                    storageInfo.Add(new StorageDTO(item.DeviceName, item.MountPoint, total / BytesInGiB, available / BytesInGiB, (total - free) / BytesInGiB, item.Status));
                }
            }
            return storageInfo;
        }
    }
}

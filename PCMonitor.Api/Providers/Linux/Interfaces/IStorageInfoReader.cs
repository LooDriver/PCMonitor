using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux.Readers.Structures;

namespace PCMonitor.Api.Providers.Linux
{
    public interface IStorageInfoReader
    {
        List<(string Device, string MountPoint, string FileSystem)> GetMountedFileSystems();

        bool TryGetFileSystemStats(string mountPoint, out StatvfsBuffer buffer);

        List<(string DeviceName, string MountPoint, MetricsStatus Status)> GetDevicesModels();
    }
}

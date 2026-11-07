using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux.Readers.Structures;
using System.Runtime.InteropServices;

namespace PCMonitor.Api.Providers.Linux.Readers
{
    public class ProcStorageInfoReader : IStorageInfoReader
    {
        [DllImport("libc", SetLastError = true, EntryPoint = "statvfs")]
        private static extern int Statvfs([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out StatvfsBuffer buffer);

        public List<(string DeviceName, string MountPoint, MetricsStatus Status)> GetDevicesModels()
        {
            List<(string DeviceName, string MountPoint, MetricsStatus Status)> devices = new();
            foreach (var item in GetMountedFileSystems())
            {
                string deviceName = "Unknown";
                MetricsStatus status = MetricsStatus.Unavailable;

                string path = Path.Combine("/sys/class/block", Path.GetFileName(item.Device));
                if (!File.Exists(Path.Combine(path, "partition")))
                {
                    string pathToRead = Path.Combine(path, "device/model");
                    if (File.Exists(pathToRead))
                    {
                        try
                        {
                            using StreamReader reader = new StreamReader(pathToRead);
                            deviceName = reader.ReadLine().Trim();
                            status = MetricsStatus.Available;
                        }
                        catch (IOException) { }
                        catch (UnauthorizedAccessException) { }
                    }
                }
                devices.Add((deviceName, item.MountPoint, status));
            }
            return devices;
        }

        public List<(string Device, string MountPoint, string FileSystem)> GetMountedFileSystems()
        {
            List<(string Device, string MountPoint, string FileSystem)> mountPoints = new();

            using StreamReader reader = new("/proc/mounts");

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 3)
                    continue;

                string device = parts[0];
                string mountPoint = parts[1];
                string fileSystem = parts[2];

                if (fileSystem != "ext4" && fileSystem != "9p")
                    continue;

                if (mountPoint.Contains("distro") || mountPoint.Contains("drivers"))
                    continue;

                mountPoints.Add((device, mountPoint, fileSystem));
            }

            return mountPoints;
        }

        public bool TryGetFileSystemStats(string mountPoint, out StatvfsBuffer buffer) => Statvfs(mountPoint, out buffer) == 0;
    }
}

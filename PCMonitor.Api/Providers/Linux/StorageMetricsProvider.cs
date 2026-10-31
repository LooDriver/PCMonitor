using PCMonitor.Api.DTO_Models;
using System.Runtime.InteropServices;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Api.Providers.Linux
{
    public class StorageMetricsProvider
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        [DllImport("libc", SetLastError = true, EntryPoint = "statvfs")]
        private static extern int Statvfs([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out StatvfsBuffer buffer);

        public List<StorageDTO> GetStorageInformation() => CalculateTotalSpace(GetMountedFileSystems());

        private List<StorageDTO> CalculateTotalSpace(List<string> mountPoints)
        {
            List<StorageDTO> storageInfo = new List<StorageDTO>();
            foreach (string mountPoint in mountPoints)
            {
                if (Statvfs(mountPoint, out StatvfsBuffer buffer) == 0)
                {
                    double total = (double)buffer.f_blocks * buffer.f_frsize;
                    double free = (double)buffer.f_bfree * buffer.f_frsize;
                    double available = (double)buffer.f_bavail * buffer.f_frsize;
                    storageInfo.Add(new StorageDTO("", mountPoint, total / BytesInGiB, available / BytesInGiB, (total - free) / BytesInGiB, MetricsStatus.Available));
                }
            }
            return storageInfo;
        }

        private List<string> GetMountedFileSystems()
        {
            List<string> mountPoints = new();

            using StreamReader reader = new("/proc/mounts");

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(' ');

                if (parts.Length < 3)
                    continue;

                string device = parts[0];
                string mountPoint = parts[1];
                string fileSystem = parts[2];

                if (fileSystem == "ext4" || fileSystem == "9p")
                {
                    if (!mountPoint.Contains("distro") && !mountPoint.Contains("drivers"))
                    {
                        mountPoints.Add(mountPoint);
                    }
                }
            }

            return mountPoints;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct StatvfsBuffer
        {
            public ulong f_bsize;
            public ulong f_frsize;

            public ulong f_blocks;
            public ulong f_bfree;
            public ulong f_bavail;

            public ulong f_files;
            public ulong f_ffree;
            public ulong f_favail;

            public ulong f_fsid;
            public ulong f_flag;
            public ulong f_namemax;

            public uint f_type;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public int[] f_spare;
        }

    }
}

using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Interfaces;
using System.Management;

namespace PCMonitor.Api.Providers.Windows
{
    public class StorageMetricsProvider : IStorageMetricsProvider
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        private DriveInfo _driveInfo;

        /// <summary>
        /// Функция для получения информации о дисках установленных в систему, таких как модель, размер, кол-во занятого места, кол-во доступного места, логическая буква диска.
        /// </summary>
        /// <returns>Обьект класса StorageDTO</returns>
        public List<StorageDTO> GetStorageInformation()
        {
            List<StorageDTO> _storageDTO = new List<StorageDTO>();
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
            foreach (ManagementObject disk in searcher.Get())
            {
                foreach (ManagementObject partition in disk.GetRelated("Win32_DiskPartition", "Win32_DiskDriveToDiskPartition", null, null, "Dependent", "Antecedent", false, null))
                {
                    foreach (ManagementObject logicalDrive in partition.GetRelated("Win32_LogicalDisk", "Win32_LogicalDiskToPartition", null, null, "Dependent", "Antecedent", false, null))
                    {
                        _driveInfo = new DriveInfo((string)logicalDrive["DeviceID"]);
                        _storageDTO.Add(new StorageDTO((string)disk["Model"], (string)logicalDrive["DeviceID"], (UInt64)partition["Size"] / BytesInGiB, (_driveInfo.TotalSize - _driveInfo.TotalFreeSpace) / BytesInGiB, _driveInfo.TotalFreeSpace / BytesInGiB, MetricsStatus.Available));
                    }
                }
            }
            return _storageDTO;
        }

    }
}

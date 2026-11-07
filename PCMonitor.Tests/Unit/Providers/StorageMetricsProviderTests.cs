using DiskInfoToolkit;
using Moq;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux;
using PCMonitor.Api.Providers.Linux.Readers.Structures;

namespace PCMonitor.Tests.Unit.Providers
{
    public class StorageMetricsProviderTests
    {
        private readonly Mock<IStorageInfoReader> _storageReader;
        private readonly StorageMetricsProvider _storageProvider;

        public StorageMetricsProviderTests()
        {
            _storageReader = new Mock<IStorageInfoReader>();
            _storageProvider = new StorageMetricsProvider(_storageReader.Object);
        }

        [Fact]
        public void GetStorageInformation_ShouldReturnStorage_WhenDataIsAvailable()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 200,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns([("Virtual Disk", "/", MetricsStatus.Available)]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/", out buffer)).Returns(true);

            var result = _storageProvider.GetStorageInformation();
            var storage = result[0];

            Assert.Single(result);

            Assert.Equal("Virtual Disk", result[0].Model);
            Assert.Equal("/", result[0].LogicalDrive);
            Assert.Equal(1000, result[0].TotalSize);
            Assert.Equal(150, result[0].AvailableSpace);
            Assert.Equal(800, result[0].UsedSpace);
            Assert.Equal(MetricsStatus.Available, result[0].Status);
        }

        [Fact]
        public void GetStorageInformation_ShouldReturnStorage_WhenModelIsUnavailable()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 200,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns([("Unknown", "/mnt/c", MetricsStatus.Unavailable)]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/c", out buffer)).Returns(true);

            var result = _storageProvider.GetStorageInformation();
            var storage = result[0];

            Assert.Single(result);

            Assert.Equal("Unknown", result[0].Model);
            Assert.Equal("/mnt/c", result[0].LogicalDrive);
            Assert.Equal(1000, result[0].TotalSize);
            Assert.Equal(800, result[0].UsedSpace);
            Assert.Equal(150, result[0].AvailableSpace);
            Assert.Equal(MetricsStatus.Unavailable, result[0].Status);
        }

        [Fact]
        public void GetStorageInformation_ShouldReturnAllStorages_WhenMultipleDevicesExist()
        {
            StatvfsBuffer bufferOne = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 200,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            StatvfsBuffer bufferTwo = new StatvfsBuffer
            {
                f_blocks = 2000,
                f_bfree = 500,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            StatvfsBuffer bufferThree = new StatvfsBuffer
            {
                f_blocks = 500,
                f_bfree = 100,
                f_bavail = 50,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns(
            [
                ("Virtual Disk", "/", MetricsStatus.Available),
                ("Unknown", "/mnt/c", MetricsStatus.Unavailable),
                ("Unknown", "/mnt/d", MetricsStatus.Unavailable)
            ]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/", out bufferOne)).Returns(true);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/c", out bufferTwo)).Returns(true);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/d", out bufferThree)).Returns(true);

            var result = _storageProvider.GetStorageInformation();

            Assert.Equal(3, result.Count);

            Assert.Equal("Virtual Disk", result[0].Model);
            Assert.Equal("/", result[0].LogicalDrive);
            Assert.Equal(1000, result[0].TotalSize);
            Assert.Equal(800, result[0].UsedSpace);
            Assert.Equal(150, result[0].AvailableSpace);
            Assert.Equal(MetricsStatus.Available, result[0].Status);


            Assert.Equal("Unknown", result[1].Model);
            Assert.Equal("/mnt/c", result[1].LogicalDrive);
            Assert.Equal(2000, result[1].TotalSize);
            Assert.Equal(1500, result[1].UsedSpace);
            Assert.Equal(150, result[1].AvailableSpace);
            Assert.Equal(MetricsStatus.Unavailable, result[1].Status);


            Assert.Equal("Unknown", result[2].Model);
            Assert.Equal("/mnt/d", result[2].LogicalDrive);
            Assert.Equal(500, result[2].TotalSize);
            Assert.Equal(400, result[2].UsedSpace);
            Assert.Equal(50, result[2].AvailableSpace);
            Assert.Equal(MetricsStatus.Unavailable, result[2].Status);
        }

        [Fact]
        public void GetStorageInformation_ShouldSkipStorage_WhenFileSystemStatsUnavailable()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 200,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns(
            [
                ("Virtual Disk", "/", MetricsStatus.Available),
                ("Unknown", "/mnt/c", MetricsStatus.Unavailable),
            ]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/", out buffer)).Returns(true);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/c", out buffer)).Returns(false);

            var result = _storageProvider.GetStorageInformation();

            Assert.Single(result);

            Assert.Equal("Virtual Disk", result[0].Model);
            Assert.Equal("/", result[0].LogicalDrive);
            Assert.Equal(1000, result[0].TotalSize);
            Assert.Equal(800, result[0].UsedSpace);
            Assert.Equal(150, result[0].AvailableSpace);
            Assert.Equal(MetricsStatus.Available, result[0].Status);

        }

        [Fact]
        public void GetStorageInformation_ShouldReturnEmptyList_WhenAllStatsUnavailable()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 200,
                f_bavail = 150,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns(
            [
                ("Virtual Disk", "/", MetricsStatus.Available),
                ("Unknown", "/mnt/c", MetricsStatus.Unavailable),
            ]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/", out buffer)).Returns(false);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/c", out buffer)).Returns(false);

            var result = _storageProvider.GetStorageInformation();

            Assert.Empty(result);

        }

        [Fact]
        public void GetStorageInformation_ShouldReturnEmptyList_WhenNoDevicesExist()
        {
            _storageReader.Setup(x => x.GetDevicesModels()).Returns([]);

            var result = _storageProvider.GetStorageInformation();

            Assert.Empty(result);

            _storageReader.Verify(
                x => x.TryGetFileSystemStats(
                    It.IsAny<string>(),
                    out It.Ref<StatvfsBuffer>.IsAny),
                Times.Never);
        }

        [Fact]
        public void GetStorageInformation_ShouldUseFragmentSize_WhenCalculatingStorageSize()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 400,
                f_bavail = 300,
                f_frsize = 2 * 1024 * 1024,
                f_bsize = 4 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns(
            [
                ("Virtual Disk", "/", MetricsStatus.Available),
            ]);

            _storageReader.Setup(x => x.TryGetFileSystemStats("/", out buffer)).Returns(true);

            var result = _storageProvider.GetStorageInformation();

            Assert.Equal("Virtual Disk", result[0].Model);
            Assert.Equal("/", result[0].LogicalDrive);
            Assert.Equal(1.95, result[0].TotalSize, 2);
            Assert.Equal(1.172, result[0].UsedSpace, 2);
            Assert.Equal(0.586, result[0].AvailableSpace, 2);
        }

        [Fact]
        public void GetStorageInformation_ShouldCalculateUsedAndAvailableSpaceSeparately()
        {
            StatvfsBuffer buffer = new StatvfsBuffer
            {
                f_blocks = 1000,
                f_bfree = 300,
                f_bavail = 200,
                f_frsize = 1024 * 1024 * 1024
            };

            _storageReader.Setup(x => x.GetDevicesModels()).Returns([("Unknown", "/mnt/c", MetricsStatus.Unavailable)]);
            _storageReader.Setup(x => x.TryGetFileSystemStats("/mnt/c", out buffer)).Returns(true);

            var result = _storageProvider.GetStorageInformation();
            var storage = result[0];

            Assert.Single(result);

            Assert.Equal("Unknown", result[0].Model);
            Assert.Equal("/mnt/c", result[0].LogicalDrive);
            Assert.Equal(1000, result[0].TotalSize);
            Assert.Equal(700, result[0].UsedSpace);
            Assert.Equal(200, result[0].AvailableSpace);
            Assert.Equal(MetricsStatus.Unavailable, result[0].Status);

        }
    }
}

using Moq;
using PCMonitor.Api.Providers.Linux;
using PCMonitor.Api.Providers.Linux.Interfaces;
using PCMonitor.Api.DTO_Models.Models;

namespace PCMonitor.Tests.Unit.Providers
{
    public class MemoryMetricsProviderTests
    {
        private readonly Mock<IMemoryInfoReader> _memoryReader;
        private readonly MemoryMetricsProvider _memoryProvider;

        public MemoryMetricsProviderTests()
        {
            _memoryReader = new Mock<IMemoryInfoReader>();
            _memoryProvider = new MemoryMetricsProvider(_memoryReader.Object);
        }

        [Fact]
        public void GetMemoryInformation_ValidData_ReturnsCorrectValues()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemFree:         2097152 kB",
                "MemAvailable:    8388608 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(8, result.Available);
            Assert.Equal(50u, result.Load);
            Assert.Equal(MetricsStatus.Available, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_MissingTotalMemory_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
           {
                "MemFree:         2097152 kB",
                "MemAvailable:    8388608 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(0, result.Total);
            Assert.Equal(8, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_MissingAvailableMemory_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:        16777216 kB",
                "MemFree:          2097152 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(0, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_InvalidTotalMemory_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       abc kB",
                "MemAvailable:    8388608 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(0, result.Total);
            Assert.Equal(8, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_InvalidAvailableMemory_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemAvailable:   abc kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(0, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_FullyAvailableMemory_ReturnsZeroLoad()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemAvailable:  16777216 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(16, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Available, result.Status);

        }

        [Fact]
        public void GetMemoryInformation_NoAvailableMemory_ReturnsFullLoad()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemAvailable:          0 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(0, result.Available);
            Assert.Equal(100u, result.Load);
            Assert.Equal(MetricsStatus.Available, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_AdditionalLines_ReturnsCorrectValues()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemFree:         2097152 kB",
                "Buffers:          524288 kB",
                "Cached:          1048576 kB",
                "MemAvailable:    8388608 kB",
                "SwapTotal:       4194304 kB",
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(16, result.Total);
            Assert.Equal(8, result.Available);
            Assert.Equal(50u, result.Load);
            Assert.Equal(MetricsStatus.Available, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_CallsReaderOnce()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       16777216 kB",
                "MemFree:         2097152 kB",
                "MemAvailable:    8388608 kB"
            });

            _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));
        }

        [Fact]
        public void GetMemoryInformation_ZeroTotalMemory_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:              0 kB",
                "MemAvailable:          0 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(0, result.Total);
            Assert.Equal(0, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }

        [Fact]
        public void GetMemoryInformation_AvailableGreaterThanTotal_ReturnsUnavailable()
        {
            _memoryReader.Setup(x => x.RawMemoryData()).Returns(new[]
            {
                "MemTotal:       8388608 kB",
                "MemAvailable:  16777216 kB"
            });

            var result = _memoryProvider.GetMemoryInformation();

            _memoryReader.Verify(x => x.RawMemoryData(), Times.Exactly(1));

            Assert.Equal(8, result.Total);
            Assert.Equal(16, result.Available);
            Assert.Equal(0u, result.Load);
            Assert.Equal(MetricsStatus.Unavailable, result.Status);
        }
    }
}
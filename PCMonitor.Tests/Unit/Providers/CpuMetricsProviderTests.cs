using Moq;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Providers.Linux;
using PCMonitor.Api.Providers.Linux.Interfaces;

namespace PCMonitor.Tests.Unit.Providers
{
    public class CpuMetricsProviderTests
    {
        private readonly Mock<ICpuTicksReader> _ticksReader;
        private readonly CpuMetricsProvider _cpuProvider;

        public CpuMetricsProviderTests()
        {
            _ticksReader = new Mock<ICpuTicksReader>();
            _cpuProvider = new CpuMetricsProvider(_ticksReader.Object);
        }

        [Fact]
        public void GetCpuInformation_FirstCall_ReturnsUnavailable()
        {
            _ticksReader.Setup(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            });

            var result = _cpuProvider.GetCpuInformation();
            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Once);

            Assert.Equal(MetricsStatus.Unavailable, result.Status);
            Assert.Equal(0, result.Load);
        }

        [Fact]
        public void GetCpuInformation_SecondCall_ReturnsAvailable()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
               "cpu", "460", "60", "90", "1900", "30", "15", "6", "9"
            });

            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(2));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(25, result.Load);
        }

        [Fact]
        public void GetCpuInformation_ThirdCall_UsesPreviousTicks()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
                "cpu", "460", "60", "90", "1900", "30", "15", "6", "9"
            }).Returns(new[]
            {
                "cpu", "760", "110", "140", "2400", "80", "40", "16", "24"
            });

            _cpuProvider.GetCpuInformation();
            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(3));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(50, result.Load);
        }

        [Fact]
        public void GetCpuInformation_NoTickChanges_ReturnsZeroLoad()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            });

            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(2));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(0, result.Load);
        }

        [Fact]
        public void GetCpuInformation_InvalidTicks_PreservesPreviousTicks()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
                "cpu", "100", "20", "30", "400"
            }).Returns(new[]
            {
                "cpu", "460", "60", "90", "1900", "30", "15", "6", "9"
            });

            _cpuProvider.GetCpuInformation();
            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(3));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(25, result.Load);
        }

        [Fact]
        public void GetCpuInformation_InvalidNumericTicks_ReturnsUnavailable()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "abc", "400", "10", "5", "2", "3"
            });

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(1));

            Assert.Equal(MetricsStatus.Unavailable, result.Status);
            Assert.Equal(0, result.Load);
        }

        [Fact]
        public void GetCpuInformation_InvalidNumericTicks_PreservesPreviousTicks()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
                "cpu", "100", "20", "abc", "400", "10", "5", "2", "3"
            }).Returns(new[]
            {
                "cpu", "460", "60", "90", "1900", "30", "15", "6", "9"
            });

            _cpuProvider.GetCpuInformation();
            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(3));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(25, result.Load);

        }

        [Fact]
        public void GetCpuInformation_DecreasedTicks_PreservesPreviousTicks()
        {
            _ticksReader.SetupSequence(x => x.GetCpuTicks()).Returns(new[]
            {
                "cpu", "100", "20", "30", "400", "10", "5", "2", "3"            
            }).Returns(new[]
            {
                "cpu", "200", "30", "40", "350", "15", "7", "3", "4"            
            }).Returns(new[]
            {
            "cpu", "460", "60", "90", "1900", "30", "15", "6", "9"
            });

            _cpuProvider.GetCpuInformation();
            _cpuProvider.GetCpuInformation();

            var result = _cpuProvider.GetCpuInformation();

            _ticksReader.Verify(x => x.GetCpuTicks(), Times.Exactly(3));

            Assert.Equal(MetricsStatus.Available, result.Status);
            Assert.Equal(25, result.Load);
        }
    }
}
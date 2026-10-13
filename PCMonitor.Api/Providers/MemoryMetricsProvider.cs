using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Interfaces;
using System.Runtime.InteropServices;

namespace PCMonitor.Api.Providers
{
    public class MemoryMetricsProvider : IMemoryMetricsProvider
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "GlobalMemoryStatusEx", SetLastError = true)]
        private static extern bool _GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public MemoryDTO GetMemoryInformation()
        {
            MEMORYSTATUSEX mEMORYSTATUSEX = new MEMORYSTATUSEX();
            _GlobalMemoryStatusEx(ref mEMORYSTATUSEX);

            return new MemoryDTO
            {
                AvailableMemory = Math.Round(mEMORYSTATUSEX.ullAvailPhys / BytesInGiB, 2),
                MemoryLoad = mEMORYSTATUSEX.dwMemoryLoad,
                TotalMemory = Math.Round(mEMORYSTATUSEX.ullTotalPhys / BytesInGiB, 2)

            };
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;

        public MEMORYSTATUSEX()
        {
            this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        }
    }
}

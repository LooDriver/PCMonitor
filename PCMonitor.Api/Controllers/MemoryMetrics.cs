using PCMonitor.Api.Models;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PCMonitor.Api.Controllers
{
    public class MemoryMetrics
    {
        const double BytesInGiB = 1024 * 1024 * 1024;
        private readonly MemoryRawData _memoryRawData = new MemoryRawData();

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "GlobalMemoryStatusEx", SetLastError = true)]
        static extern bool _GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public string GetMemoryInformation()
        {
            MEMORYSTATUSEX mEMORYSTATUSEX = new MEMORYSTATUSEX();
            _GlobalMemoryStatusEx(ref mEMORYSTATUSEX);
            _memoryRawData.AvailableMemory = Math.Round(mEMORYSTATUSEX.ullAvailPhys / BytesInGiB, 2);
            _memoryRawData.TotalMemory = Math.Round(mEMORYSTATUSEX.ullTotalPhys / BytesInGiB, 2);
            _memoryRawData.MemoryLoad = mEMORYSTATUSEX.dwMemoryLoad;
            return JsonSerializer.Serialize(_memoryRawData);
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

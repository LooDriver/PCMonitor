using System.Runtime.InteropServices;
using System.Text;

namespace PCMonitor.Api.Controllers
{
    public class MemoryMetrics
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "GlobalMemoryStatusEx", SetLastError = true)]
        static extern bool _GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public string GetMemoryInformation()
        {
            MEMORYSTATUSEX mEMORYSTATUSEX = new MEMORYSTATUSEX();
            _GlobalMemoryStatusEx(ref mEMORYSTATUSEX);
            StringBuilder memoryInfo = new StringBuilder();
            memoryInfo.AppendLine($"{Math.Round(mEMORYSTATUSEX.ullAvailPhys / BytesInGiB, 2)}GB | {Math.Round(mEMORYSTATUSEX.ullTotalPhys / BytesInGiB, 2)}GB | {mEMORYSTATUSEX.dwMemoryLoad}%");
            return memoryInfo.ToString();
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

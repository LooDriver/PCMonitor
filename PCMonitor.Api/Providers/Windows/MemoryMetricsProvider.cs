using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.DTO_Models.Models;
using PCMonitor.Api.Interfaces;
using System.Runtime.InteropServices;

namespace PCMonitor.Api.Providers.Windows
{
    public class MemoryMetricsProvider : IMemoryMetricsProvider
    {
        const double BytesInGiB = 1024 * 1024 * 1024;

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "GlobalMemoryStatusEx", SetLastError = true)]
        private static extern bool _GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        /// <summary>
        /// Функция получения полный обьем, доступного и загруженности ОЗУ в Windows
        /// </summary>
        /// <returns>DTO модель ОЗУ</returns>
        public MemoryDTO GetMemoryInformation()
        {
            MEMORYSTATUSEX mEMORYSTATUSEX = new MEMORYSTATUSEX();
            if (_GlobalMemoryStatusEx(ref mEMORYSTATUSEX))
            {

                return new MemoryDTO
                {
                    Available = mEMORYSTATUSEX.ullAvailPhys / BytesInGiB,
                    Load = mEMORYSTATUSEX.dwMemoryLoad,
                    Total = mEMORYSTATUSEX.ullTotalPhys / BytesInGiB,
                    Status = MetricsStatus.Available
                    
                };
            }
            return new MemoryDTO
            {
                Available = 0,
                Load = 0,
                Total = 0,
                Status = MetricsStatus.Unavailable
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

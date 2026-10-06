using PCMonitor.Api.DTO_Models;
using PCMonitor.Api.Models;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace PCMonitor.Api.Metrics
{

    public class CpuMetrics
    {
        [DllImport("kernel32.dll")]
        private static extern bool GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);

        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME
        {
            public uint LowDateTime;
            public uint HighDateTime;
        }

        private CpuRawData GetCpuRawData()
        {
            GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);
            return new CpuRawData(((ulong)kernelTime.HighDateTime << 32) | kernelTime.LowDateTime, ((ulong)userTime.HighDateTime << 32) | userTime.LowDateTime, ((ulong)idleTime.HighDateTime << 32) | idleTime.LowDateTime);

        }

        public CpuDTO GetAverageCpuLoad()
        {
            CpuRawData firstCall = GetCpuRawData();
            Thread.Sleep(500);
            CpuRawData secondCall = GetCpuRawData();
            var kernel = secondCall.KernelTime - firstCall.KernelTime;
            var user = secondCall.UserTime - firstCall.UserTime;
            var idle = secondCall.IdleTime - firstCall.IdleTime;

            float activeLoad = kernel + user - idle;
            var total = kernel + user;

            return new CpuDTO
            {
                CpuLoad = (int)(activeLoad / total * 100)
            };
        }
    }
}

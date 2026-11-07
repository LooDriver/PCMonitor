using System.Runtime.InteropServices;

namespace PCMonitor.Api.Providers.Linux.Readers.Structures
{

    [StructLayout(LayoutKind.Sequential)]
    public struct StatvfsBuffer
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

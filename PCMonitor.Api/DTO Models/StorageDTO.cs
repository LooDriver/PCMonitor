namespace PCMonitor.Api.DTO_Models
{
    public class StorageDTO
    {
        public string Model { get; set; }
        public string LogicalDrive { get; set; }
        public double TotalSize { get; set; }
        public double UsedSpace { get; set; }
        public double AvailableSpace { get; set; }

        public StorageDTO(string model, string logicalDrive, double totalSize, double usedSpace, double availableSpace)
        {
            Model = model;
            LogicalDrive = logicalDrive;
            TotalSize = totalSize;
            UsedSpace = usedSpace;
            AvailableSpace = availableSpace;
        }
    }
}

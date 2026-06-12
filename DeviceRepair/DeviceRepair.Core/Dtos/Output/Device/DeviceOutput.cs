namespace DeviceRepair.Core.Dtos.Output.Device
{
    /// <summary>
    /// 设备信息出参
    /// </summary>
    public class DeviceOutput
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public string? DeviceType { get; set; }
        public string? Location { get; set; }
    }
}

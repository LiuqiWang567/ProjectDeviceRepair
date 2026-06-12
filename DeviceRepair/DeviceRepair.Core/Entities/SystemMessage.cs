namespace DeviceRepair.Core.Entities
{
    public class SystemMessage
    {
        public int Id { get; set; }
        public int ReceiveUserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreateTime { get; set; }
    }
}

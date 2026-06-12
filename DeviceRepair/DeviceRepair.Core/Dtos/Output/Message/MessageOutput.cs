namespace DeviceRepair.Core.Dtos.Output.Message
{
    /// <summary>
    /// 系统消息出参
    /// </summary>
    public class MessageOutput
    {
        public int Id { get; set; }
        public int ReceiveUserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreateTime { get; set; }
    }
}

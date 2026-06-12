using System.ComponentModel.DataAnnotations;

namespace DeviceRepair.Core.Dtos.Input.Message
{
    /// <summary>
    /// 新增/编辑消息入参
    /// </summary>
    public class MessageInput
    {
        public int Id { get; set; }

        [Required]
        public int ReceiveUserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Content { get; set; } = string.Empty;
    }
}

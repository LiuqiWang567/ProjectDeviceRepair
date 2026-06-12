using System.ComponentModel.DataAnnotations;

namespace DeviceRepair.Core.Dtos.Input.RepairOrder
{
    /// <summary>
    /// 新增/编辑工单入参
    /// </summary>
    public class OrderInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "请选择用户")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "请选择设备")]
        public int DeviceId { get; set; }

        [Required(ErrorMessage = "问题描述不能为空")]
        [MaxLength(500)]
        public string ProblemDesc { get; set; } = string.Empty;

        public int? RepairUserId { get; set; }
        public string? RepairRemark { get; set; }
    }
}

using DeviceRepair.Core.Enums;

namespace DeviceRepair.Core.Dtos.Output.RepairOrder
{
    /// <summary>
    /// 工单基础信息出参
    /// </summary>
    public class OrderOutput
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DeviceId { get; set; }
        public string ProblemDesc { get; set; } = string.Empty;
        public OrderStatus OrderStatus { get; set; }
        public int? RepairUserId { get; set; }
        public string? RepairRemark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? FinishTime { get; set; }
    }

    /// <summary>
    /// 工单联表分页出参（Dapper 专用）
    /// </summary>
    public class OrderPageOutput
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string ProblemDesc { get; set; } = string.Empty;
        public OrderStatus OrderStatus { get; set; }
        public DateTime CreateTime { get; set; }
    }
}

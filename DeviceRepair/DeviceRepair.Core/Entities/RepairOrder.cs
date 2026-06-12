using DeviceRepair.Core.Enums;

namespace DeviceRepair.Core.Entities
{
    public class RepairOrder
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
        public bool IsDeleted { get; set; }

        // 导航属性（EF Core联表使用）
        public User User { get; set; } = null!;
        public Device Device { get; set; } = null!;
        public User? RepairUser { get; set; }
    }
}

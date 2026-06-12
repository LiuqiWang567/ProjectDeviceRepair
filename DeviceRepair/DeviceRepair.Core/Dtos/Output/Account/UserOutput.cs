using DeviceRepair.Core.Enums;

namespace DeviceRepair.Core.Dtos.Output.Account
{
    /// <summary>
    /// 用户信息出参（屏蔽密码）
    /// </summary>
    public class UserOutput
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? RealName { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreateTime { get; set; }
    }
}

namespace DeviceRepair.Core.Enums
{
    /// <summary>
    /// 用户角色
    /// </summary>
    public enum UserRole
    {
        Staff = 0,     // 普通员工
        RepairMan = 1, // 维修员
        Admin = 2      // 管理员
    }

    /// <summary>
    /// 工单状态
    /// </summary>
    public enum OrderStatus
    {
        WaitAccept = 0, // 待接单
        Processing = 1, // 处理中
        Finished = 2,   // 已完成
        Cancel = 3      // 已作废
    }
}

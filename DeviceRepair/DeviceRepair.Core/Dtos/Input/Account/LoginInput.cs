namespace DeviceRepair.Core.Dtos.Input.Account
{
    /// <summary>
    /// 登录入参
    /// </summary>
    public class LoginInput
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

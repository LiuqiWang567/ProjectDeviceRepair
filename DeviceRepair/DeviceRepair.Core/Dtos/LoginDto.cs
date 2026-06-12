namespace DeviceRepair.Core.Dtos
{
    /// <summary>
    /// 登录请求参数
    /// </summary>
    public class LoginDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

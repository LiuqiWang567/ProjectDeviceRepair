using DeviceRepair.Core;
using DeviceRepair.Core.Dtos;
using DeviceRepair.Core.Dtos.Input.Account;

namespace DeviceRepair.Core.Interfaces
{
    public interface IAccountService
    {
        /// <summary>
        /// 登录
        /// </summary>
        Task<ResultModel<string>> LoginAsync(LoginInput dto);
    }
}

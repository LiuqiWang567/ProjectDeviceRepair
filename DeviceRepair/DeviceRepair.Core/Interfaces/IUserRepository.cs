using DeviceRepair.Core.Dtos.Input.Account;
using DeviceRepair.Core.Entities;

namespace DeviceRepair.Core.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        /// <summary>
        /// 校验账号密码
        /// </summary>
        Task<User?> CheckLoginAsync(LoginInput login);
    }
}

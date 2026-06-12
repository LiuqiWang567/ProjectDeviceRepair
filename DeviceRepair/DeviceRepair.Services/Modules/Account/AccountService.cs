using DeviceRepair.Core;
using DeviceRepair.Core.Dtos;
using DeviceRepair.Core.Dtos.Input.Account;
using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Utils;
using Microsoft.Extensions.Configuration;

namespace DeviceRepair.Services.Modules.Account
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AccountService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public async Task<ResultModel<string>> LoginAsync(LoginInput dto)
        {
            // 1. 调用仓储查询用户
            User? user = await _userRepo.CheckLoginAsync( dto);
            if (user == null)
            {
                return ResultModel<string>.Fail("账号或密码错误", 401);
            }

            // 2. 读取JWT配置、生成Token
            string secret = _config["Jwt:SecretKey"]!;
            int expire = int.Parse(_config["Jwt:ExpireMinutes"]!);
            string token = JwtHelper.GenerateToken(user, secret, expire);

            return ResultModel<string>.Success(token, "登录成功");
        }
    }
}

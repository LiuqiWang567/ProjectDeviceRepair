using DeviceRepair.Core;
using DeviceRepair.Core.Dtos;
using DeviceRepair.Core.Dtos.Input.Account;
using DeviceRepair.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeviceRepair.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        /// <summary>
        /// 登录接口 POST
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous] // 关键：匿名访问，不走JWT校验

        public async Task<ActionResult<ResultModel<string>>> Login([FromBody] LoginInput dto)
        {
            var result = await _accountService.LoginAsync(dto);
            return Ok(result);
        }
    }
}

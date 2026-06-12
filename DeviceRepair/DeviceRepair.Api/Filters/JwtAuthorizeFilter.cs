using DeviceRepair.Core;
using DeviceRepair.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace DeviceRepair.Api.Filters
{
    /// <summary>
    /// JWT 授权+角色校验过滤器
    /// </summary>
   
//    实现两件核心事：
//校验请求是否携带合法 JWT（判断用户有没有登录）；
//结合你之前写的[AllowRole] 标签，校验登录用户角色是否有权访问当前接口；
//继承 IAuthorizationFilter：授权过滤器，在接口参数校验、业务代码执行之前最先触发，专门做登录、权限拦截。
    public class JwtAuthorizeFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // 1. 判断接口是否跳过授权（标记 [AllowAnonymous] 则直接放行）作用：如果接口 / 控制器上加了框架自带的 [AllowAnonymous]（比如登录、注册接口），直接放行，不做任何登录和权限校验。
           // 举例：登录接口必须匿名访问，就标记[AllowAnonymous]，走到这里直接跳过后续逻辑。
            var isAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(m => m is Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute);
            if (isAnonymous) return;

            // 2. 获取当前登录用户身份,状态码 401：标准含义「未授权 / 未登录」
            var user = context.HttpContext.User;
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new OkObjectResult(ResultModel<string>.Fail("未登录或Token无效", 401));
                return;
            }

            // 3. 获取当前用户角色
            var roleStr = user.Claims.FirstOrDefault(c => c.Type == "Role")?.Value;
            if (!Enum.TryParse<UserRole>(roleStr, out var currentRole))
            {
                context.Result = new OkObjectResult(ResultModel<string>.Fail("角色信息异常", 403));
                return;
            }

            // 4. 读取接口允许的角色
            var allowRoleAttr = context.ActionDescriptor.EndpointMetadata
                .FirstOrDefault(m => m is AllowRoleAttribute) as AllowRoleAttribute;

            // 未标记角色 = 默认登录即可访问
            if (allowRoleAttr == null) return;

            // 不在允许角色列表 → 无权访问
            if (!allowRoleAttr.AllowRoles.Contains(currentRole))
            {
                context.Result = new OkObjectResult(ResultModel<string>.Fail("当前角色无访问权限", 403));
            }
        }
    }
}

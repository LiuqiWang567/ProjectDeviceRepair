using DeviceRepair.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace DeviceRepair.Api.Filters
{
    /// <summary>
    /// 全局模型参数校验过滤器
    /// </summary>
//    怎么启用这个过滤器（必须配置才生效）
//    方式 1：全局注册（整个项目所有接口都生效，企业最常用）,在 Program.cs 注册，所有控制器 / 接口自动走参数校验
//    // 在 var builder = WebApplication.CreateBuilder(args); 下方添加
//builder.Services.AddControllers(options =>
//{
//        // 注册全局模型校验过滤器
//        options.Filters.Add<ModelValidateFilter>();
//    });
//    方式 2：控制器单独使用（只给某个控制器生效）
//[ModelValidateFilter] // 特性标注
//    public class AccountController : ControllerBase
//    {
//        // 内部所有接口都会触发校验
//    }

    public class ModelValidateFilter : IActionFilter
    {
//        IActionFilter 是 ASP.NET Core 内置动作过滤器，两个生命周期方法：
//OnActionExecuting：接口方法执行之前触发（你核心逻辑写在这里）
//OnActionExecuted：接口方法执行完毕之后触发（这里空着不用）

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 参数不合法
//            前端传过来的 DTO 加了[Required]、[MaxLength] 等数据注解后，框架会自动校验；
//ModelState.IsValid = false 代表参数不合法（必填项为空、长度超限、格式错误等）。
            if (!context.ModelState.IsValid)
            {
                // 拼接错误信息
                var errMsg = string.Join("；", context.ModelState
                    .Where(m => m.Value != null && m.Value.Errors.Any())
                    .Select(m => m.Value!.Errors.First().ErrorMessage));

                //按项目统一的 ResultModel 格式返回错误，保证全项目返回格式一致。
                context.Result = new OkObjectResult(ResultModel<string>.Fail($"参数校验失败：{errMsg}", 400));
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // 执行后逻辑，此处无需处理
        }
    }
}

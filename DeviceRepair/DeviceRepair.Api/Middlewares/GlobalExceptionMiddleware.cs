using DeviceRepair.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace DeviceRepair.Api.Middlewares
{
    /// <summary>
    /// 这是全局异常中间件，拦截整个请求管道里所有未被 try-catch 捕获的代码异常，统一记日志、统一返回固定格式错误报文，避免程序直接崩溃、抛出原生报错堆栈。
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
       // RequestDelegate _next：请求管道里下一个组件，ASP.NET Core 中间件是链式执行的。
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        //逻辑一句话：全程监听请求，一旦任何环节抛异常，立刻拦截、打日志、返回统一错误。

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // 执行后续管道
                await _next(context);// 放行，执行后续所有中间件、过滤器、接口代码
            }
            catch (Exception ex)
            {
                // 记录异常日志
                _logger.LogError(ex, "全局异常：{Msg}", ex.Message);

                // 构造统一返回结果
                var result = ResultModel<string>.Fail("服务器内部错误，请稍后重试", 500);

                // 设置响应头
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                // 序列化返回
                var json = JsonSerializer.Serialize(result);
                await context.Response.WriteAsync(json);
            }
        }
    }

    // 扩展方法，方便一行注册
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalException(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}

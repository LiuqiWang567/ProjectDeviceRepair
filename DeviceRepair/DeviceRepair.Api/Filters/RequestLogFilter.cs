using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Security.Claims;

namespace DeviceRepair.Api.Filters
{
    /// <summary>
    /// 接口请求日志过滤器
    /// </summary>
    public class RequestLogFilter : IActionFilter
    {
        private readonly ILogger<RequestLogFilter> _logger;
        private Stopwatch _stopwatch = null!;


        public RequestLogFilter(ILogger<RequestLogFilter> logger)
        {
            //泛型 <RequestLogFilter>：日志里会自动标记来源类，方便排查是哪段代码打的日志。

            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            // 从 JWT 解析当前登录用户ID，无登录则显示「匿名」
            var userId = context.HttpContext.User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "匿名";

            // 获取请求接口路径 /api/v1/Account/login
            var path = context.HttpContext.Request.Path;
            // 获取请求方式 GET/POST/PUT/DELETE
            var method = context.HttpContext.Request.Method;

            // 输出结构化日志
            _logger.LogInformation(
                "【接口请求】用户ID：{UserId}，请求地址：{Path}，请求方式：{Method}，时间：{Time}",
                userId, path, method, DateTime.Now);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            long costMs = _stopwatch.ElapsedMilliseconds;

            // 全局异常判断
            if (context.Exception != null)
            {
                _logger.LogError(context.Exception, "【接口异常】耗时:{Cost}ms", costMs);
            }
            else
            {
                _logger.LogInformation("【接口结束】耗时:{Cost}ms", costMs);
            }
        }
    }
}

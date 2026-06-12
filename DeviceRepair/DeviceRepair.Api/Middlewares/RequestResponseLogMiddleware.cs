using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace DeviceRepair.Api.Middlewares
{
    /// <summary>
    /// 请求响应耗时日志中间件
    /// </summary>
    public class RequestResponseLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLogMiddleware> _logger;

        public RequestResponseLogMiddleware(RequestDelegate next, ILogger<RequestResponseLogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            var path = context.Request.Path;
            var method = context.Request.Method;

            await _next(context);

            sw.Stop();
            var statusCode = context.Response.StatusCode;
            var costMs = sw.ElapsedMilliseconds;

            _logger.LogInformation(
                "【接口监控】路径:{Path} 方式:{Method} 状态码:{StatusCode} 耗时:{Cost}ms",
                path, method, statusCode, costMs);
        }
    }

    public static class RequestResponseLogMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestResponseLog(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestResponseLogMiddleware>();
        }
    }
}

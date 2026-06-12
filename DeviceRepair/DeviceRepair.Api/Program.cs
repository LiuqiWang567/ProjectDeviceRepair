using DeviceRepair.Api.Extensions;
using DeviceRepair.Api.Middlewares;
using DeviceRepair.Infrastructure.Utils;

var builder = WebApplication.CreateBuilder(args);

// 初始化配置工具
ConfigHelper.Configuration = builder.Configuration;

// 服务注册
builder.Services.AddDbAndRepositories(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsPolicy();          // 新增：注册跨域策略
builder.Services.AddGlobalFilters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();

var app = builder.Build();

// 数据库迁移 + 种子数据
await app.Services.InitDatabaseWithSeedData();

// 中间件管道（顺序固定）
app.UseGlobalException();
app.UseCors("AllowAllCors");              // 修正：和策略名保持一致
app.UseRequestResponseLog();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
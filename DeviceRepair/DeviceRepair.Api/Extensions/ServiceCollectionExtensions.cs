// 先补充引用（加到文件顶部）
using DeviceRepair.Api.Filters;
using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Enums;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Data;
using DeviceRepair.Infrastructure.Repositories;
using DeviceRepair.Infrastructure.Utils;
using DeviceRepair.Services.Modules.Account;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace DeviceRepair.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 注册EF + 仓储
        /// </summary>
        public static void AddDbAndRepositories(this IServiceCollection services, IConfiguration config)
        {
            string connStr = config.GetConnectionString("SqlServer")!;
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(connStr);
            });
            // 初始化 Dapper 连接串
            DapperHelper.Init(config);
        }

        /// <summary>
        /// 注册JWT认证
        /// </summary>
        public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
        {
            // 1. 从配置文件读取JWT加密密钥
            string secretKey = config["Jwt:SecretKey"]!;

            // 2. 启用认证，默认使用JWT方案
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    // 配置Token校验规则
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,        // 不校验令牌签发方
                        ValidateAudience = false,      // 不校验令牌接收方
                        ValidateLifetime = true,       // 必开：校验令牌是否过期
                                                       // 验签密钥：必须和生成Token的密钥完全一致，防止篡改
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                    };
                });

            // 3. 启用授权功能（配合 [Authorize] 特性使用）
            services.AddAuthorization();
        }

        /// <summary>
        /// 注册跨域CORS
        /// </summary>
        public static void AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                // 定义跨域策略：开发/内网环境允许所有来源
                options.AddPolicy("AllowAllCors", policy =>
                {
                    policy.AllowAnyOrigin()    // 允许所有域名
                          .AllowAnyMethod()   // 允许所有请求方式 GET/POST/PUT/DELETE
                          .AllowAnyHeader();  // 允许所有请求头
                });
            });
        }
        /// <summary>
        /// 注册Swagger + 集成JWT授权（解决Token输入框问题）
        /// </summary>
        public static void AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                // 定义JWT安全方案
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "格式：Bearer 空格 Token"
                });

                // 全局启用JWT校验
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
        }

        /// <summary>
        /// 注册所有业务服务
        /// </summary>
        public static void AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            // 用户仓储
            services.AddScoped<IUserRepository, UserRepository>();
            // 设备仓储
            services.AddScoped<IBaseRepository<Device>, DeviceRepository>();
            // 工单仓储
            services.AddScoped<IBaseRepository<RepairOrder>, RepairOrderRepository>();
            // 消息仓储
            services.AddScoped<IBaseRepository<SystemMessage>, SystemMessageRepository>();
            // Dapper 专属仓储
            services.AddScoped<IOrderDapperRepository, OrderDapperRepository>();


        }

        /// <summary>
        /// 【重点】执行EF迁移 + 初始化种子数据
        /// 放在扩展类，统一管理数据库初始化
        /// </summary>
        public static async Task InitDatabaseWithSeedData(this IServiceProvider serviceProvider)
        {
            // 创建作用域，获取DbContext（不能直接根容器取DbContext）
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // 1. 执行EF迁移（自动建库、建表、更新表结构）
            await dbContext.Database.MigrateAsync();

            // 2. 初始化用户种子数据
            if (!await dbContext.Users.AnyAsync())
            {
                dbContext.Users.AddRange(
                    new User { UserName = "staff", Password = "123456", RealName = "普通员工", Role = UserRole.Staff },
                    new User { UserName = "repair", Password = "123456", RealName = "维修员", Role = UserRole.RepairMan },
                    new User { UserName = "admin", Password = "123456", RealName = "管理员", Role = UserRole.Admin }
                );
            }

            // 3. 初始化设备种子数据
            if (!await dbContext.Devices.AnyAsync())
            {
                dbContext.Devices.AddRange(
                    new Device { DeviceName = "办公电脑A", DeviceType = "电脑", Location = "1楼办公室" },
                    new Device { DeviceName = "打印机01", DeviceType = "打印机", Location = "前台" }
                );
            }

            // 4. 统一保存
            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// 注册全局过滤器：参数校验、授权、请求日志等
        /// </summary>
        public static void AddGlobalFilters(this IServiceCollection services)
        {
            services.AddControllers(options =>
            {
                // 按执行顺序添加过滤器（顺序建议：授权 → 参数校验 → 日志）
                options.Filters.Add<JwtAuthorizeFilter>();    // 授权过滤器（最先执行）
                options.Filters.Add<ModelValidateFilter>();   // 模型参数校验
                options.Filters.Add<RequestLogFilter>();      // 请求日志
            });
        }

     
    }
}

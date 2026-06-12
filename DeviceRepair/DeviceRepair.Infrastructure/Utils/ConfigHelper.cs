using Microsoft.Extensions.Configuration;

namespace DeviceRepair.Infrastructure.Utils
{
    //.NET 官方推荐用依赖注入传 IConfiguration，而非静态全局变量。现在这种（静态帮助类）,适合：个人练习、小型项目、快速开发

    public static class ConfigHelper
    {
        //这是一个静态配置帮助类，专门用来读取项目配置文件里的数据库连接字符串，后续代码不用反复写读取逻辑，直接调用方法就能拿到连接串。
        public static IConfiguration Configuration { get; set; } = null!;
        //IConfiguration：.NET 配置根对象，代表整个 appsettings.json 文件。
        //固定语法：专门读取 appsettings.json 里 ConnectionStrings 节点下名为 SqlServer 的配置。
        public static string GetConnectionString()
        {
            //任意地方调用拿连接串,string conn = ConfigHelper.GetConnectionString();

            return Configuration.GetConnectionString("SqlServer") ?? string.Empty;
        }
    }
}

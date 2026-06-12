using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DeviceRepair.Infrastructure.Utils
{
//    这是 Dapper 数据库操作帮助类
//Dapper 是轻量级数据库框架，比原生 ADO.NET 写法简单、性能高，用来替代部分 EF Core，专门执行原生 SQL 查 / 增 / 删 / 改。
//这个类把「创建连接、执行 SQL、释放资源」封装好，业务代码直接调用方法就行，不用重复写连接数据库的代码。

    public static class DapperHelper
    {
        private static string _connStr = string.Empty;

        /// <summary>
        /// 初始化连接字符串
        /// </summary>
        public static void Init(IConfiguration config)
        {
            _connStr = config.GetConnectionString("SqlServer") ?? string.Empty;
        }

        /// <summary>
        /// 获取数据库连接
        /// </summary>
        private static IDbConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }

        /// <summary>
        /// 单表/多表查询
        /// </summary>
        public static async Task<List<T>> QueryAsync<T>(string sql, object? param = null)
        {
            //using 关键字：代码执行完自动关闭、释放数据库连接，不用手动写 conn.Close()，避免连接泄露
            using var conn = GetConnection();
            return (await conn.QueryAsync<T>(sql, param)).ToList();
        }

        /// <summary>
        /// 执行增删改SQL,专门执行 INSERT / UPDATE / DELETE 语句
        /// </summary>
        public static async Task<int> ExecuteAsync(string sql, object? param = null)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, param);
        }
    }
}

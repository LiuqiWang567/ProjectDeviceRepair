using DeviceRepair.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceRepair.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
        public DbSet<SystemMessage> SystemMessages => Set<SystemMessage>();

        // 全局软删除过滤,业务不真的删除数据库数据，只通过 IsDeleted 布尔字段标记 “已删除”
//!u.IsDeleted：查询用户 / 设备 / 维修单时，自动过滤掉标记删除的数据，每次查询都会拼接 WHERE IsDeleted=0
//m => true：消息表不开启软删除，查询不过滤任何数据
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Device>().HasQueryFilter(d => !d.IsDeleted);
            modelBuilder.Entity<RepairOrder>().HasQueryFilter(o => !o.IsDeleted);
            modelBuilder.Entity<SystemMessage>().HasQueryFilter(m => true);
        }
    }
}

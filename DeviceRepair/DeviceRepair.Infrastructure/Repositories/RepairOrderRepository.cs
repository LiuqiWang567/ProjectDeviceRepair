using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceRepair.Infrastructure.Repositories
{
    public class RepairOrderRepository : IBaseRepository<RepairOrder>
    {
        private readonly AppDbContext _db;

        public RepairOrderRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<RepairOrder>> GetListAsync()
        {
            return await _db.RepairOrders.ToListAsync();
        }

        public async Task<RepairOrder?> GetByIdAsync(int id)
        {
            return await _db.RepairOrders.FindAsync(id);
        }

        public async Task AddAsync(RepairOrder entity)
        {
            await _db.RepairOrders.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(RepairOrder entity)
        {
            _db.RepairOrders.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await GetByIdAsync(id);
            if (order != null)
            {
                order.IsDeleted = true;
                await UpdateAsync(order);
            }
        }
    }
}
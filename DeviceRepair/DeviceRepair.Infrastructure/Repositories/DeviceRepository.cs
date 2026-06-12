using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceRepair.Infrastructure.Repositories
{
    public class DeviceRepository : IBaseRepository<Device>
    {
        private readonly AppDbContext _db;

        public DeviceRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Device>> GetListAsync()
        {
            return await _db.Devices.ToListAsync();
        }

        public async Task<Device?> GetByIdAsync(int id)
        {
            return await _db.Devices.FindAsync(id);
        }

        public async Task AddAsync(Device entity)
        {
            await _db.Devices.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Device entity)
        {
            _db.Devices.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var device = await GetByIdAsync(id);
            if (device != null)
            {
                // 软删除
                device.IsDeleted = true;
                await UpdateAsync(device);
            }
        }
    }
}
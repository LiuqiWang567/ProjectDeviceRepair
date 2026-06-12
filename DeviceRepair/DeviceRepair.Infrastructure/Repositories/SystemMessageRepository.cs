using DeviceRepair.Core.Entities;
using DeviceRepair.Core.Interfaces;
using DeviceRepair.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeviceRepair.Infrastructure.Repositories
{
    public class SystemMessageRepository : IBaseRepository<SystemMessage>
    {
        private readonly AppDbContext _db;

        public SystemMessageRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<SystemMessage>> GetListAsync()
        {
            return await _db.SystemMessages.ToListAsync();
        }

        public async Task<SystemMessage?> GetByIdAsync(int id)
        {
            return await _db.SystemMessages.FindAsync(id);
        }

        public async Task AddAsync(SystemMessage entity)
        {
            await _db.SystemMessages.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(SystemMessage entity)
        {
            _db.SystemMessages.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var msg = await GetByIdAsync(id);
            if (msg != null)
            {
                // 消息表也使用软删除
                msg.IsRead = true;
                await UpdateAsync(msg);
            }
        }
    }
}
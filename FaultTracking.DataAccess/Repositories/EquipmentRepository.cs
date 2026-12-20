using FaultTracking.Common.Entities;
using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.DataAccess.Repositories;

public class EquipmentRepository : GenericRepository<Equipment>, IEquipmentRepository
{
    public EquipmentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Equipment?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(e => e.Code == code);
}

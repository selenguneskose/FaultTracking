using FaultTracking.Common.Entities;
using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.DataAccess.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email) =>
        await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
}

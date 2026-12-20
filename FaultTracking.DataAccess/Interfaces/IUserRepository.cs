using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

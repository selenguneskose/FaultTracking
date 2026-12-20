using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface IEquipmentRepository : IRepository<Equipment>
{
    Task<Equipment?> GetByCodeAsync(string code);
}

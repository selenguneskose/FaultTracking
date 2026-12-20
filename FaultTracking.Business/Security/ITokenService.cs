using FaultTracking.Common.Dtos;
using FaultTracking.Common.Entities;

namespace FaultTracking.Business.Security;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}

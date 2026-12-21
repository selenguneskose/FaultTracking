using System.Security.Claims;
using FaultTracking.Common.Enums;

namespace FaultTracking.API.Extensions;

// Biletin (token) icindeki bilgileri okumak icin kisayollar
public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static UserRole GetRole(this ClaimsPrincipal user) =>
        Enum.Parse<UserRole>(user.FindFirstValue(ClaimTypes.Role)!);
}

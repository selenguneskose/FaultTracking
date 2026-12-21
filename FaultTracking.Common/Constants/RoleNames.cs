namespace FaultTracking.Common.Constants;

// Rol adlarini her yere elle yazmamak icin (yazim hatasi riskini siler)
public static class RoleNames
{
    public const string Citizen = "Citizen";
    public const string Operator = "Operator";
    public const string TeamLeader = "TeamLeader";
    public const string Admin = "Admin";
    public const string Staff = "Operator,Admin";
}

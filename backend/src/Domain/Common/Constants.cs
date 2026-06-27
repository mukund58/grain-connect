namespace backend.Domain.Common;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Farmer = "Farmer";
    public const string Buyer = "Buyer";
    public const string WarehouseManager = "WarehouseManager";
    public const string MarketOfficer = "MarketOfficer";
}

public static class Policies
{
    public const string RequireAdmin = "RequireAdmin";
}

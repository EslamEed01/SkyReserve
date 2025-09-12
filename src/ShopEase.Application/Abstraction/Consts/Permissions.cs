namespace ShopEase.Application.Abstraction.Consts
{
    public static class Permissions
    {


        public static string Type { get; } = "permissions";
        // Product Management
        public const string GetProducts = "products:read";
        public const string AddProducts = "products:add";
        public const string UpdateProducts = "products:update";
        public const string DeleteProducts = "products:delete";

        // Category Management
        public const string GetCategories = "categories:read";
        public const string AddCategories = "categories:add";
        public const string UpdateCategories = "categories:update";
        public const string DeleteCategories = "categories:delete";

        // Order Management
        public const string GetOrders = "orders:read";
        public const string AddOrders = "orders:add";
        public const string UpdateOrders = "orders:update";
        public const string DeleteOrders = "orders:delete";

        // Customer Management
        public const string GetCustomers = "customers:read";
        public const string AddCustomers = "customers:add";
        public const string UpdateCustomers = "customers:update";
        public const string DeleteCustomers = "customers:delete";


        // User Management
        public const string GetUsers = "users:read";
        public const string AddUsers = "users:add";
        public const string UpdateUsers = "users:update";

        // Role Management
        public const string GetRoles = "roles:read";
        public const string AddRoles = "roles:add";
        public const string UpdateRoles = "roles:update";

        public static IList<string?> GetAllPermissions() =>
            typeof(Permissions).GetFields().Select(x => x.GetValue(x) as string).ToList();


    }
}

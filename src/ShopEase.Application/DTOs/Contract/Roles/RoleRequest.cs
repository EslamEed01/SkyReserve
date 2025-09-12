namespace ShopEase.Application.DTOs.Contract.Roles
{

    public record RoleRequest

    (

    string Name,
    IList<string> Permissions
    );

}

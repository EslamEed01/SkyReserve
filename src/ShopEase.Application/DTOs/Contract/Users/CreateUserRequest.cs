namespace ShopEase.Application.DTOs.Contract.Users
{
    public record CreateUserRequest
    (
        int id,
        string firstName,
        string lastName,
        string email,
        string password,
        IList<string> Roles




    );
}

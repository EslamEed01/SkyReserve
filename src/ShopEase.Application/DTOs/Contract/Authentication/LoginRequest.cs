namespace ShopEase.Application.DTOs.Contract.Authentication
{
    public record LoginRequest
    (
        string Email,
        string Password
    );
}

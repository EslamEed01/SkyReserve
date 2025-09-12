namespace ShopEase.Application.DTOs.Contract.Authentication
{
    public record RefreshTokenRequest(
    string Token,
    string RefreshToken
);
}

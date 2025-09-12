namespace ShopEase.Application.DTOs.Contract.Authentication
{
    public record ResetPasswordRequest(
    string Email,
    string Code,
    string NewPassword
);
}

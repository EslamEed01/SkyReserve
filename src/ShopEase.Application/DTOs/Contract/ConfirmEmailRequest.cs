namespace ShopEase.Application.DTOs.Contract
{
    public record ConfirmEmailRequest(
    string UserId,
    string Code
);
}

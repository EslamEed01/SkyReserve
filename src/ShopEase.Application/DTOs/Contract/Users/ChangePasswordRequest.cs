namespace ShopEase.Application.DTOs.Contract.Users
{
    public record ChangePasswordRequest
    (

        string CurrentPassword,
        string NewPassword


    );
}

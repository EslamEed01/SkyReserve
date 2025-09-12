namespace ShopEase.Application.Abstraction.Consts
{
    public static class RegexPatterns
    {
        /// <summary>
        /// Password regex pattern that requires:
        /// - At least 8 characters
        /// - At least one lowercase letter
        /// - At least one uppercase letter
        /// - At least one non-alphanumeric character (special character)
        /// </summary>
        public static readonly string Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\W).{8,}$";
    }
}
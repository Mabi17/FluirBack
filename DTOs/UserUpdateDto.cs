namespace AuthAPI.DTOs
{
    public class UserUpdateDto
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }

        public string? PhoneNumber { get; set; }
        public string? PhoneNumberConfirmed { get; set; }

        public string? Password { get; set; }
        public string? PasswordConfirmed { get; set; }
    }

}
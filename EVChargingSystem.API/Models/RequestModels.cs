namespace EVChargingSystem.API.Models
{
    public class LoginRequest
    {
        public string NIC { get; set; } = string.Empty;
    }

    public class UserLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}


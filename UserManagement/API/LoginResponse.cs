namespace UserManagement.API
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public object User { get; set; } = new { };
    }
}

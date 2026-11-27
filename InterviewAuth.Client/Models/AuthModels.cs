namespace InterviewAuth.Client.Models
{
    public class AuthRequest
    {
        public string Username { get; set; } = "";

        public string PasswordHash { get; set; } = "";
    }

    public class AuthResponse
    {
        public bool Success { get; set; }

        public bool IsLocked { get; set; }

        public string Message { get; set; } = "";
    }
}
namespace InterviewAuth.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public int LoginFailed { get; set; } = 0;

        public bool IsLocked { get; set; } = false;
    }
}
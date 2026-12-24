namespace Task.DTOs
{
    public class RefreshTokenDto
    {
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}

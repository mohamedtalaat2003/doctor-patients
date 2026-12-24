using System.ComponentModel.DataAnnotations;

namespace Task.DTOs
{
    public class RequestRefreshTokenDto
    {
        [Required(ErrorMessage = "Refresh token is required.")]
        public string? RefreshToken { get; set; }
    }
}

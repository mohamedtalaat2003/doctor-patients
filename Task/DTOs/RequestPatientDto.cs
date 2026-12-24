using System.ComponentModel.DataAnnotations;

namespace Task.DTOs
{
    public class RequestPatientDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(256, ErrorMessage = "Name must be 256 characters or less.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Phone is required.")]
        [MaxLength(256, ErrorMessage = "Phone must be 256 characters or less.")]
        public string? Phone { get; set; }

        [MaxLength(256, ErrorMessage = "Address must be 256 characters or less.")]
        public string? Address { get; set; }

        public string? Description { get; set; }

        [MaxLength(256, ErrorMessage = "Image URL must be 256 characters or less.")]
        public string? ImagesUrl { get; set; }
    }
}

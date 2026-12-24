namespace Task.DTOs
{
    public class ResponsePatientDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public string? ImagesUrl { get; set; }
    }
}

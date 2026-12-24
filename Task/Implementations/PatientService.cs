using Task.DTOs;
using Task.Interfaces;
using Task.Models;

namespace Task.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly TaskContext _db;
        private readonly IImageService _imageService;

        public PatientService(TaskContext db, IImageService imageService)
        {
            _db = db;
            _imageService = imageService;
        }

        public async Task<ResponsePatientDto> AddPatient(int doctorId, RequestPatientDto requestPatientDto)
        {
            string? imageUrl = null;

            if (requestPatientDto.Image is not null)
                imageUrl = await _imageService.UploadImage(requestPatientDto.Image);

            var patient = new Patient
            {
                Name = requestPatientDto.Name,
                Phone = requestPatientDto.Phone,
                Address = requestPatientDto.Address,
                Description = requestPatientDto.Description,
                ImagesUrl = imageUrl,
                DoctorId = doctorId
            };

            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();

            return new ResponsePatientDto
            {
                Id = patient.Id,
                Name = patient.Name,
                Phone = patient.Phone,
                Address = patient.Address,
                Description = patient.Description,
                ImagesUrl = patient.ImagesUrl
            };
        }
    }
}

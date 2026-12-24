using Microsoft.EntityFrameworkCore;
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
                DoctorId = patient.DoctorId,
                Name = patient.Name,
                Phone = patient.Phone,
                Address = patient.Address,
                Description = patient.Description,
                ImagesUrl = patient.ImagesUrl
            };
        }

        public async Task<List<ResponsePatientDto>> GetPatients(int doctorId)
        {
            return await _db.Patients
                .Where(p => p.DoctorId == doctorId)
                .Select(p => new ResponsePatientDto
                {
                    Id = p.Id,
                    DoctorId = p.DoctorId,
                    Name = p.Name,
                    Phone = p.Phone,
                    Address = p.Address,
                    Description = p.Description,
                    ImagesUrl = p.ImagesUrl
                })
                .ToListAsync();
        }

        public async Task<ResponsePatientDto?> UpdatePatient(int doctorId, int patientId, RequestPatientDto requestPatientDto)
        {
            var patient = await _db.Patients
                .SingleOrDefaultAsync(p => p.Id == patientId && p.DoctorId == doctorId);

            if (patient is null)
                return null;

            if (requestPatientDto.Image is not null)
                patient.ImagesUrl = await _imageService.UploadImage(requestPatientDto.Image);

            patient.Name = requestPatientDto.Name;
            patient.Phone = requestPatientDto.Phone;
            patient.Address = requestPatientDto.Address;
            patient.Description = requestPatientDto.Description;

            await _db.SaveChangesAsync();

            return new ResponsePatientDto
            {
                Id = patient.Id,
                DoctorId = patient.DoctorId,
                Name = patient.Name,
                Phone = patient.Phone,
                Address = patient.Address,
                Description = patient.Description,
                ImagesUrl = patient.ImagesUrl
            };
        }

        public async Task<bool> DeletePatient(int doctorId, int patientId)
        {
            var patient = await _db.Patients
                .SingleOrDefaultAsync(p => p.Id == patientId && p.DoctorId == doctorId);

            if (patient is null)
                return false;

            _db.Patients.Remove(patient);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}

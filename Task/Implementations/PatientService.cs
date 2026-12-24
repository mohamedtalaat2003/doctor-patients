using Task.DTOs;
using Task.Interfaces;
using Task.Models;

namespace Task.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly TaskContext _db;

        public PatientService(TaskContext db)
        {
            _db = db;
        }

        public async Task<ResponsePatientDto> AddPatient(int doctorId, RequestPatientDto requestPatientDto)
        {
            var patient = new Patient
            {
                Name = requestPatientDto.Name,
                Phone = requestPatientDto.Phone,
                Address = requestPatientDto.Address,
                Description = requestPatientDto.Description,
                ImagesUrl = requestPatientDto.ImagesUrl,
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

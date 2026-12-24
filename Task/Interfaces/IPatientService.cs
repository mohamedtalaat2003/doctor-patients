using Task.DTOs;

namespace Task.Interfaces
{
    public interface IPatientService
    {
        Task<ResponsePatientDto> AddPatient(int doctorId, RequestPatientDto requestPatientDto);
        Task<List<ResponsePatientDto>> GetPatients(int doctorId);
        Task<ResponsePatientDto?> UpdatePatient(int doctorId, int patientId, RequestPatientDto requestPatientDto);
        Task<bool> DeletePatient(int doctorId, int patientId);
    }
}

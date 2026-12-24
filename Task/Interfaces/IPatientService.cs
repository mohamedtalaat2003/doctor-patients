using Task.DTOs;

namespace Task.Interfaces
{
    public interface IPatientService
    {
        Task<ResponsePatientDto> AddPatient(int doctorId, RequestPatientDto requestPatientDto);
    }
}

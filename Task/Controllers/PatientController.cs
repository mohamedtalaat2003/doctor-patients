using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task.DTOs;
using Task.Interfaces;

namespace Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly IImageService _imageService;

        public PatientController(IPatientService patientService, IImageService imageService)
        {
            _patientService = patientService;
            _imageService = imageService;
        }

        [HttpPost]
        public async Task<IActionResult> AddPatient([FromForm] RequestPatientDto model)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var doctorId))
                return Unauthorized();

            if (model.Image is not null && !_imageService.IsValidImage(model.Image))
                return BadRequest(new { message = "Only jpg, jpeg, png, gif and webp images are allowed." });

            var response = await _patientService.AddPatient(doctorId, model);

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var doctorId))
                return Unauthorized();

            var response = await _patientService.GetPatients(doctorId);

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromForm] RequestPatientDto model)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var doctorId))
                return Unauthorized();

            if (model.Image is not null && !_imageService.IsValidImage(model.Image))
                return BadRequest(new { message = "Only jpg, jpeg, png, gif and webp images are allowed." });

            var response = await _patientService.UpdatePatient(doctorId, id, model);

            if (response is null)
                return NotFound(new { message = "Patient not found" });

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var doctorId))
                return Unauthorized();

            var isDeleted = await _patientService.DeletePatient(doctorId, id);

            if (!isDeleted)
                return NotFound(new { message = "Patient not found" });

            return Ok(new { message = "Patient deleted" });
        }
    }
}

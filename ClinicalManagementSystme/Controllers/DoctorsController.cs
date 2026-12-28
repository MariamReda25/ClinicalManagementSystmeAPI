using ClinicalManagementSystme.DTOs.DoctorDTOs;
using ClinicalManagementSystme.Services;
using ClinicalManagementSystme.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementSystme.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status500InternalServerError)]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDTO>>> GetAll (CancellationToken ct)
        {
          var doctors =  await _doctorService.GetAllDoctorsAsync(ct);
           return Ok(doctors);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDTO>> GetById (int id,CancellationToken ct)
        {
           var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);
            return (doctor is null) ? NotFound() : Ok(doctor);
        }

        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(DoctorDTO),StatusCodes.Status201Created)]
        [HttpPost]
        public async Task<IActionResult> Create (CreateDoctorDTO doctorDTO,CancellationToken ct)
        {
           var doctor = await _doctorService.CreateDoctorAsync(doctorDTO, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor?.Id }, doctor);

        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update (int id,UpdateDoctorDTO doctorDTO,CancellationToken ct)
        {
            var isUpdated = await _doctorService.UpdateDoctorAsync(id, doctorDTO, ct);
            return isUpdated ? NoContent() : NotFound();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete (int id,CancellationToken ct)
        {
            var isDeleted = await _doctorService.DeleteDoctorAsync(id, ct);
            return isDeleted ? NoContent() : NotFound();
        }

    }
}

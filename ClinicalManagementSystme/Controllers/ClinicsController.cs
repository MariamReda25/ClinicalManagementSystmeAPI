using ClinicalManagementSystme.DTOs.ClinicDTOs;
using ClinicalManagementSystme.Services;
using ClinicalManagementSystme.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementSystme.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;
        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }


        [ProducesResponseType(typeof(IEnumerable<ClinicDTO>),StatusCodes.Status200OK)]
        [HttpGet]
        // 200 [Shapping] OR 500
        public async Task<ActionResult<IEnumerable<ClinicDTO>>> GetAll(CancellationToken ct)
        {
            var clinics = await _clinicService.GetAllClinicsAsync(ct);
            return Ok(clinics);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        // Template -> Affect url
        [HttpGet("{id:int}")]
        // 200 [Shapping] OR 500 OR 404
        public async Task<ActionResult<ClinicDTO>> GetById (int id,CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id, ct);
            if (clinic is null)
                return NotFound();

            return Ok(clinic);
        }

        [ProducesResponseType(typeof(ClinicDTO),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [HttpPost]
        // 201 [Shapping] OR 500 OR 400 OR 409
        public async Task<ActionResult<ClinicDTO>> CreateClinic (CreateClinicDTO clinic,CancellationToken ct = default)
        {
            var createdClinic = await _clinicService.CreateClinicAsync(clinic, ct);

            /* [Location]: (URL to retrevie Resource)
             *  ActionName: Action that can retrevie created resource
             *  RouteValues: values required to retrevie created resource
             * [Body]:
             *  Value: Created Resource 
             * [StatusCode]:
             *  201 or 400
             */
            return CreatedAtAction(nameof(GetById), new { id = createdClinic?.Id }, createdClinic);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id:int}")]
        // 204 [No-Shapping] OR 500 OR 404 OR 400
        public async Task<IActionResult> Update(int id,UpdateClinicDTO clinic,CancellationToken ct)
        {
           var isUpdated = await _clinicService.UpdateClinciAsync(id, clinic, ct);
            return isUpdated ? NoContent() : NotFound();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [HttpPatch("{id:int}/status")]
        // 204 [No-Shapping] OR 500 OR 404 OR 400
        public async Task<IActionResult> ChangeActiveStatus(int id,UpdateClinicStatusDTO clinic,CancellationToken ct)
        {
            var isUpdated = await _clinicService.SetStatusAsync(id, clinic, ct);
            return isUpdated ? NoContent() : NotFound();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id:int}")]
        // 204 [No-Shapping] OR 500 OR 404 
        public async Task<IActionResult> Delete (int id,CancellationToken ct)
        {
            var isDeleted = await _clinicService.DeleteClinicAsync(id, ct);
            return isDeleted ? NoContent() : NotFound();
        }
    }
}

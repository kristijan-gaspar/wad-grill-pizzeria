using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace WebAPI.Controllers
{
    [Route("api/alergen")]
    [ApiController]
    public class AlergenController : ControllerBase
    {
        private readonly IAlergenService _service;
        public AlergenController(IAlergenService service)
        {
           
            _service = service;
        }

        // api/alergen
        [HttpGet]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<IEnumerable<AlergenReadDto>>> GetAll()
        {
            try
            {
                var alergeni = await _service.GetAll();
                return Ok(alergeni);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // api/alergen/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<AlergenReadDto>> GetById(int id)
        {
            try
            {
                var alergen = await _service.GetById(id);
                return Ok(alergen);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // api/alergen
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AlergenReadDto>> Create([FromBody] AlergenCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var createdAlergen = await _service.Create(value);
                return CreatedAtAction(nameof(GetById), new { id = createdAlergen.Id }, createdAlergen);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // api/alergen/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, [FromBody] AlergenCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                await _service.Update(id, value);

                return Ok(new { Message = $"Alergen s ID {id} uspješno ažuriran." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // api/alergen/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}

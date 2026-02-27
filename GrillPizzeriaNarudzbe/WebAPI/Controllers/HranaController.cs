using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BL.DTOs;
using BL.Interfaces;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [Route("api/hrana")]
    [ApiController]
    public class HranaController : ControllerBase
    {
        private readonly IHranaService _service;
        private readonly ILogService _logService;
        public HranaController( IHranaService service, ILogService logService)
        {
            _service = service;
            _logService = logService;
        }

        // GET: api/hrana
        [HttpGet]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<IEnumerable<HranaReadDto>>> GetAll(int page = 1, int count = 10)
        {
            try
            {
                var hranaDto = await _service.GetAll(page, count);
                return Ok(hranaDto);

            }
            catch (KeyNotFoundException ex)
            {
                await _logService.AddLog("Info", $"Nema dostupne hrane za stranicu {page} sa {count} zapisa po stranici.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom dohvaćanja hrane: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/hrana/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<HranaReadDto>> GetById(int id)
        {
            try
            {
                var hranaDto = await _service.GetById(id);
                return Ok(hranaDto);
            }
            catch (KeyNotFoundException ex)
            {
                await _logService.AddLog("Info", $"Hrana s ID-om {id} nije pronađena.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom dohvaćanja hrane s ID-om {id}: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/hrana
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HranaReadDto>> Create([FromBody] HranaCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _logService.AddLog("Error", $"Greška prilikom validacije modela: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
                    return BadRequest(ModelState);
                }

                var createdHrana = await _service.Create(value);

                return CreatedAtAction(nameof(GetById), new { id = createdHrana.Id }, createdHrana);
            }
            catch (ArgumentException ex)
            {
                await _logService.AddLog("Warning", $"Greška prilikom stvaranja hrane: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom stvaranja hrane: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }


        // PUT: api/hrana/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, [FromBody] HranaCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _logService.AddLog("Error", $"Greška prilikom validacije modela: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
                    return BadRequest(ModelState);
                }

                await _service.Update(id, value);

                return Ok(new { Message = $"Hrana s ID-om {id} uspješno ažurirana." });
            }
            catch (KeyNotFoundException ex)
            {
                await _logService.AddLog("Info", $"Hrana s ID-om {id} nije pronađena za ažuriranje.");
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                await _logService.AddLog("Warning", $"Greška prilikom ažuriranja hrane: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom ažuriranja hrane s ID-om {id}: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE: api/hrana/{id}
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
                await _logService.AddLog("Info", $"Hrana s ID-om {id} nije pronađena za brisanje.");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom brisanja hrane s ID-om {id}: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/hrana/search
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<IEnumerable<HranaReadDto>>> Search(string name, int? kategorijaId, int page = 1, int count = 10)
        {
            try
            {
                var result = await _service.Search(name, kategorijaId, page, count);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await _logService.AddLog("Error", $"Greška prilikom pretrage hrane: {ex.Message}");
                return StatusCode(500, ex.Message);
            }

        }
    }

}

using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/kategorija")]
    [ApiController]
    public class KategorijaController : ControllerBase
    {
        private readonly IKategorijaService _service;
        public KategorijaController( IKategorijaService service)
        {
            _service = service;
        }

        // api/kategorija
        [HttpGet]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<IEnumerable<KategorijaReadDto>>> GetAll()
        {
            try
            {
                var kategorije = await _service.GetAll();

                return Ok(kategorije);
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

        // api/kategorija/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Korisnik")]
        public async Task<ActionResult<KategorijaReadDto>> GetById(int id)
        {
            try
            {
                var kategorija = await _service.GetById(id);
                return Ok(kategorija);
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

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<KategorijaReadDto>> Create([FromBody] KategorijaCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var createdKategorija = await _service.Create(value);
                return CreatedAtAction(nameof(GetById), new { id = createdKategorija.Id }, createdKategorija);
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, [FromBody] KategorijaCreateUpdateDto value)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _service.Update(id, value);
                 
                return Ok(new { Message = $"Kategorija s ID {id} uspješno ažurirana." });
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

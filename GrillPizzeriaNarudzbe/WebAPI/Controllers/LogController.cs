using BL.DTOs;
using BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [Route("api/log")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class LogController : ControllerBase
    {
       
        private readonly ILogService _service;
        public LogController( ILogService service)
        {
            _service = service;
        }

        [HttpGet("get/{n?}")]
        public async Task<ActionResult<IEnumerable<LogDto>>> Get(int n = 10)
        {
            try
            {
                var logs = await _service.GetLast(n);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> Count()
        {
            try
            {
                var count = await _service.Count();
                return Ok(new { UkupanBroj = count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using MusicPlatform.Application.DTOs;
using MusicPlatform.Application.Services;

namespace MusicPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstrumentsController : ControllerBase
    {
        private readonly IInstrumentService _service;

        public InstrumentsController(IInstrumentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InstrumentDto>>> GetAll()
        {
            var instruments = await _service.GetAllAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult<InstrumentDto>> Create([FromBody] CreateInstrumentDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return Ok(created);
        }
    }
}

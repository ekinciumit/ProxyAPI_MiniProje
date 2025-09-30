using Microsoft.AspNetCore.Mvc;
using ProxyAPI_MiniProje.DTOs;
using ProxyAPI_MiniProje.Interfaces;
using ProxyAPI_MiniProje.Models;

namespace ProxyAPI_MiniProje.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AircraftController : ControllerBase
    {
        private readonly IAircraftService _service;

        public AircraftController(IAircraftService service) => _service = service;

        [HttpGet]
        public ActionResult<IEnumerable<Aircraft>> GetAll() => Ok(_service.GetAll());

        [HttpGet("{id:int}")]
        public ActionResult<Aircraft> GetById(int id)
        {
            var a = _service.GetById(id);
            return a is null ? NotFound() : Ok(a);
        }

        [HttpPost]
        public ActionResult<Aircraft> Create([FromBody] AircraftCreateDto dto)
        {
            var created = _service.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Aircraft> Update(int id, [FromBody] AircraftUpdateDto dto)
        {
            var updated = _service.Update(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var ok = _service.Delete(id);
            return ok ? NoContent() : NotFound();
        }
    }
}

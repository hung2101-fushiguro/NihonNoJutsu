using KanjiMaster.Application.Kanjis.Commands; // Thêm using mới
using KanjiMaster.Application.Kanjis.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanjiMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KanjiController : ControllerBase
    {
        private readonly IMediator _mediator;

        public KanjiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ── CÁC ENDPOINT ĐỌC (ai cũng truy cập được) ──

        [HttpGet]
        public async Task<IActionResult> GetAllKanjis()
        {
            var result = await _mediator.Send(new GetAllKanjisQuery());
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchKanjis([FromQuery] string q)
        {
            var result = await _mediator.Send(new SearchKanjisQuery { SearchTerm = q ?? string.Empty });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKanjiById(int id)
        {
            var result = await _mediator.Send(new GetKanjiByIdQuery { Id = id });
            if (result == null) return NotFound();
            return Ok(result);
        }

        // ── CÁC ENDPOINT GHI (chỉ Admin mới được dùng) ──

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateKanji([FromBody] CreateKanjiCommand command)
        {
            var newId = await _mediator.Send(command);
            // Trả về HTTP 201 Created + URL để lấy resource vừa tạo
            return CreatedAtAction(nameof(GetKanjiById), new { id = newId }, new { id = newId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateKanji(int id, [FromBody] UpdateKanjiCommand command)
        {
            // Đảm bảo Id trong URL và trong body phải khớp nhau
            if (id != command.Id) return BadRequest("Id không khớp");

            var success = await _mediator.Send(command);
            if (!success) return NotFound();
            return NoContent(); // HTTP 204 - thành công nhưng không có data trả về
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteKanji(int id)
        {
            var success = await _mediator.Send(new DeleteKanjiCommand { Id = id });
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
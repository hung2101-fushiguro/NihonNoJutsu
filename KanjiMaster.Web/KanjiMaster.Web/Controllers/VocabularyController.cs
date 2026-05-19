using KanjiMaster.Application.DTOs;
using KanjiMaster.Application.Vocabularies.Commands;
using KanjiMaster.Application.Vocabularies.Queries; // Trỏ đến nơi chứa GetAllVocabulariesQuery
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KanjiMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VocabularyController : ControllerBase
    {
        private readonly IMediator _mediator;

        // Bơm Chakra lõi MediatR vào Controller
        public VocabularyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // [GET] api/vocabulary
        // Chiêu thức này cho phép Frontend lấy toàn bộ băng đạn từ vựng lên Admin
        [HttpGet]
        public async Task<ActionResult<List<VocabularyDto>>> GetAll()
        {
            // Triệu hồi lệnh lấy dữ liệu mà chúng ta vừa rèn ở hiệp trước
            var query = new GetAllVocabulariesQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] CreateVocabularyCommand command)
        {
            var vocabId = await _mediator.Send(command);
            return Ok(vocabId);
        }
        // [PUT] api/vocabulary/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateVocabularyCommand command)
        {
            if (id != command.Id) return BadRequest("Lỗi lệch khớp Không gian (ID không khớp)!");

            var success = await _mediator.Send(command);
            if (!success) return NotFound("Không tìm thấy Từ vựng này trong Long Mạch!");

            return NoContent();
        }

        // [DELETE] api/vocabulary/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteVocabularyCommand { Id = id };
            var success = await _mediator.Send(command);

            if (!success) return NotFound("Không tìm thấy Từ vựng này!");
            return NoContent();
        }
    }
}
using KanjiMaster.Application.Vocabularies.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KanjiMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SearchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: /api/search/romaji?q=gakusei
        [HttpGet("romaji")]
        public async Task<IActionResult> AnalyzeRomaji([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest("Vui lòng nhập romaji.");

            var query = new AnalyzeRomajiQuery { Romaji = q };
            var result = await _mediator.Send(query);

            if (result == null) return NotFound();

            return Ok(result);
        }
    }
}
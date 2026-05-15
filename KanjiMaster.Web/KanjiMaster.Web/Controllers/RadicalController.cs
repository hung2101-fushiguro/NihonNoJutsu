using KanjiMaster.Application.Radicals.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KanjiMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RadicalController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RadicalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: /api/radical
        [HttpGet]
        public async Task<IActionResult> GetAllRadicals()
        {
            var query = new GetAllRadicalsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
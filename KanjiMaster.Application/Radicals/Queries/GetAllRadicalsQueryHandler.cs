using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Radicals.Queries
{
    public class GetAllRadicalsQueryHandler : IRequestHandler<GetAllRadicalsQuery, IEnumerable<RadicalDto>>
    {
        private readonly IRadicalRepository _repository;

        public GetAllRadicalsQueryHandler(IRadicalRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RadicalDto>> Handle(GetAllRadicalsQuery request, CancellationToken cancellationToken)
        {
            var radicals = await _repository.GetAllAsync();

            return radicals.Select(r => new RadicalDto
            {
                Id = r.Id,
                Character = r.Character,
                Meaning = r.Meaning,
                SinoVietnamese = r.SinoVietnamese,
                StrokeCount = r.StrokeCount
            });
        }
    }
}
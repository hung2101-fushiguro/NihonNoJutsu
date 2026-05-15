using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    public class SearchKanjisQueryHandler : IRequestHandler<SearchKanjisQuery, IEnumerable<KanjiDto>>
    {
        private readonly IKanjiRepository _repository;

        public SearchKanjisQueryHandler(IKanjiRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<KanjiDto>> Handle(SearchKanjisQuery request, CancellationToken cancellationToken)
        {
            // Retrieve filtered entities from the database
            var kanjis = await _repository.SearchAsync(request.SearchTerm);

            // Map entities to DTOs to send back to the UI
            return kanjis.Select(k => new KanjiDto
            {
                Id = k.Id,
                Character = k.Character,
                Meaning = k.Meaning,
                SinoVietnamese = k.SinoVietnamese,
                JlptLevel = k.JlptLevel
            });
        }
    }
}
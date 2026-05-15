using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    // The handler must implement IRequestHandler mapping the specific Query to the Expected Result
    public class GetAllKanjisQueryHandler : IRequestHandler<GetAllKanjisQuery, IEnumerable<KanjiDto>>
    {
        private readonly IKanjiRepository _repository;

        // Inject the repository to access data
        public GetAllKanjisQueryHandler(IKanjiRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<KanjiDto>> Handle(GetAllKanjisQuery request, CancellationToken cancellationToken)
        {
            // 1. Get raw entities from the database
            var kanjis = await _repository.GetAllAsync();

            // 2. Map Entities to DTOs manually 
            // (Later we can use AutoMapper, but manual mapping is clearer for beginners)
            var dtos = kanjis.Select(k => new KanjiDto
            {
                Id = k.Id,
                Character = k.Character,
                Meaning = k.Meaning,
                SinoVietnamese = k.SinoVietnamese,
                JlptLevel = k.JlptLevel
            });

            // 3. Return the clean data to the caller
            return dtos;
        }
    }
}
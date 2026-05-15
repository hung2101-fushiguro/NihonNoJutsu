using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Vocabularies.Queries
{
    public class AnalyzeRomajiQueryHandler : IRequestHandler<AnalyzeRomajiQuery, RomajiBreakdownDto?>
    {
        private readonly IVocabularyRepository _repository;

        public AnalyzeRomajiQueryHandler(IVocabularyRepository repository)
        {
            _repository = repository;
        }

        public async Task<RomajiBreakdownDto?> Handle(AnalyzeRomajiQuery request, CancellationToken cancellationToken)
        {
            var vocab = await _repository.GetByRomajiAsync(request.Romaji);

            if (vocab == null) return null;

            return new RomajiBreakdownDto
            {
                Word = vocab.Word,
                Reading = vocab.Reading,
                Romaji = vocab.Romaji,
                Meaning = vocab.Meaning,
                // Extract the Kanjis from the bridge table and map them to DTOs
                BrokenDownKanjis = vocab.KanjiVocabularies.Select(kv => new KanjiDto
                {
                    Id = kv.Kanji.Id,
                    Character = kv.Kanji.Character,
                    Meaning = kv.Kanji.Meaning,
                    SinoVietnamese = kv.Kanji.SinoVietnamese,
                    Onyomi = kv.Kanji.Onyomi,
                    Kunyomi = kv.Kanji.Kunyomi,
                    JlptLevel = kv.Kanji.JlptLevel
                }).ToList()
            };
        }
    }
}
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    public class GetKanjiByIdQueryHandler : IRequestHandler<GetKanjiByIdQuery, KanjiDto?>
    {
        private readonly IKanjiRepository _repository;

        public GetKanjiByIdQueryHandler(IKanjiRepository repository)
        {
            _repository = repository;
        }

        public async Task<KanjiDto?> Handle(GetKanjiByIdQuery request, CancellationToken cancellationToken)
        {
            var kanji = await _repository.GetByIdAsync(request.Id);

            if (kanji == null)
            {
                return null;
            }

            return new KanjiDto
            {
                Id = kanji.Id,
                Character = kanji.Character,
                Meaning = kanji.Meaning,
                SinoVietnamese = kanji.SinoVietnamese,
                Onyomi = kanji.Onyomi,
                Kunyomi = kanji.Kunyomi,
                JlptLevel = kanji.JlptLevel,

                // RESTORED CHAKRA: Pass the stroke count and the hint to the frontend
                StrokeCount = kanji.StrokeCount,
                Hint = kanji.Hint,

                Vocabularies = kanji.KanjiVocabularies.Select(kv => new VocabularyDto
                {
                    Word = kv.Vocabulary.Word,
                    Reading = kv.Vocabulary.Reading,
                    Romaji = kv.Vocabulary.Romaji,
                    Meaning = kv.Vocabulary.Meaning
                }).ToList(),

                // Map the included radicals
                Radicals = kanji.KanjiRadicals.Select(kr => new RadicalDto
                {
                    Id = kr.Radical.Id,
                    Character = kr.Radical.Character,
                    Meaning = kr.Radical.Meaning,
                    SinoVietnamese = kr.Radical.SinoVietnamese,
                    StrokeCount = kr.Radical.StrokeCount
                }).ToList()
            };
        }
    }
}
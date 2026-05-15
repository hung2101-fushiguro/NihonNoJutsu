using KanjiMaster.Domain.Entities;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Commands
{
    public class CreateKanjiCommandHandler : IRequestHandler<CreateKanjiCommand, int>
    {
        private readonly IKanjiRepository _kanjiRepository;

        public CreateKanjiCommandHandler(IKanjiRepository kanjiRepository)
        {
            _kanjiRepository = kanjiRepository;
        }

        public async Task<int> Handle(CreateKanjiCommand request, CancellationToken cancellationToken)
        {
            var kanji = new Kanji
            {
                Character = request.Character,
                Meaning = request.Meaning,
                SinoVietnamese = request.SinoVietnamese,
                Onyomi = request.Onyomi,
                Kunyomi = request.Kunyomi,
                JlptLevel = request.JlptLevel,
                StrokeCount = request.StrokeCount,
            };

            // Dùng method mới — lưu Kanji và bộ thủ cùng lúc
            await _kanjiRepository.AddWithRadicalsAsync(kanji, request.RadicalIds);
            return kanji.Id;
        }
    }
}
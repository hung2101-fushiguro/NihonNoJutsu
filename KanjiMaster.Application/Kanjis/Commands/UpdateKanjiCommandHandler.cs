using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Commands
{
    public class UpdateKanjiCommandHandler : IRequestHandler<UpdateKanjiCommand, bool>
    {
        private readonly IKanjiRepository _kanjiRepository;

        public UpdateKanjiCommandHandler(IKanjiRepository kanjiRepository)
        {
            _kanjiRepository = kanjiRepository;
        }

        public async Task<bool> Handle(UpdateKanjiCommand request, CancellationToken cancellationToken)
        {
            var kanji = await _kanjiRepository.GetByIdAsync(request.Id);
            if (kanji == null) return false;

            kanji.Character = request.Character;
            kanji.Meaning = request.Meaning;
            kanji.SinoVietnamese = request.SinoVietnamese;
            kanji.Onyomi = request.Onyomi;
            kanji.Kunyomi = request.Kunyomi;
            kanji.JlptLevel = request.JlptLevel;
            kanji.StrokeCount = request.StrokeCount;

            // Dùng method mới — cập nhật Kanji và thay bộ thủ cùng lúc
            await _kanjiRepository.UpdateWithRadicalsAsync(kanji, request.RadicalIds);
            return true;
        }
    }
}
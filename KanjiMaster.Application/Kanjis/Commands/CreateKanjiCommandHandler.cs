using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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
                Hint = request.Hint,

                // THUẬT LÝ TƯỞNG HÓA: Truyền trực tiếp năng lượng từ vựng vào ngay lúc tạo
                // Hệ thống (EF Core) sẽ tự động sinh ra các dòng tương ứng trong bảng KanjiVocabulary
                KanjiVocabularies = request.VocabularyIds != null
                    ? request.VocabularyIds.Select(vocabId => new KanjiVocabulary { VocabularyId = vocabId }).ToList()
                    : new List<KanjiVocabulary>()
            };

            // Vẫn dùng method cũ của cậu để xử lý phần bộ thủ
            await _kanjiRepository.AddWithRadicalsAsync(kanji, request.RadicalIds);

            return kanji.Id;
        }
    }
}
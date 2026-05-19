using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;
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
            // Triệu hồi Chân thân của Kanji từ Database
            var kanji = await _kanjiRepository.GetByIdAsync(request.Id);
            if (kanji == null) return false;

            // 1. Cập nhật các chỉ số cơ bản
            kanji.Character = request.Character;
            kanji.Meaning = request.Meaning;
            kanji.SinoVietnamese = request.SinoVietnamese;
            kanji.Onyomi = request.Onyomi;
            kanji.Kunyomi = request.Kunyomi;
            kanji.JlptLevel = request.JlptLevel;
            kanji.StrokeCount = request.StrokeCount;
            kanji.Hint = request.Hint;

            // 2. THUẬT THANH TẨY VÀ TÁI TẠO TỪ VỰNG
            // Đảm bảo túi chứa không bị null
            if (kanji.KanjiVocabularies == null)
            {
                kanji.KanjiVocabularies = new List<KanjiVocabulary>();
            }

            // Càn quét sạch sẽ các liên kết từ vựng cũ trong Database
            kanji.KanjiVocabularies.Clear();

            // Truyền năng lượng từ vựng mới (do Admin vừa chọn) vào
            if (request.VocabularyIds != null && request.VocabularyIds.Any())
            {
                foreach (var vocabId in request.VocabularyIds)
                {
                    kanji.KanjiVocabularies.Add(new KanjiVocabulary
                    {
                        KanjiId = kanji.Id,
                        VocabularyId = vocabId
                    });
                }
            }

            // 3. Thi triển chiêu thức cũ để lưu xuống Database
            // Cỗ máy EF Core sẽ tự động nhận ra sự thay đổi của KanjiVocabularies ở Bước 2 
            // và thực hiện các lệnh DELETE/INSERT tương ứng vào bảng trung gian một cách hoàn hảo!
            await _kanjiRepository.UpdateWithRadicalsAsync(kanji, request.RadicalIds);

            return true;
        }
    }
}
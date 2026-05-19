using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;
using KanjiMaster.Domain.Interfaces;
using MediatR;
using WanaKanaShaapu;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class CreateVocabularyCommandHandler : IRequestHandler<CreateVocabularyCommand, int>
    {
        private readonly IVocabularyRepository _repository;

        public CreateVocabularyCommandHandler(IVocabularyRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(CreateVocabularyCommand request, CancellationToken cancellationToken)
        {
            // THUẬT LÝ TƯỞNG HÓA: Tự động dịch cách đọc (Hiragana) sang Romaji
            var romaji = WanaKana.ToRomaji(request.Reading).ToLower();

            var vocab = new Vocabulary
            {
                Word = request.Word,
                Reading = request.Reading,
                Romaji = romaji,
                Meaning = request.Meaning,

                // TRUYỀN NĂNG LƯỢNG MỚI: Bơm 3 thuộc tính từ Command vào Entity
                JlptLevel = request.JlptLevel,
                Textbook = request.Textbook,
                Lesson = request.Lesson
            };

            // Gọi hàm AddAsync trong Repository để lưu thẳng xuống Long Mạch
            await _repository.AddAsync(vocab);

            return vocab.Id;
        }
    }
}
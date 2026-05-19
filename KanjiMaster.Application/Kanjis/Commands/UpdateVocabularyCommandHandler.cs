using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Domain.Interfaces;
using MediatR;
using WanaKanaShaapu;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class UpdateVocabularyCommandHandler : IRequestHandler<UpdateVocabularyCommand, bool>
    {
        private readonly IVocabularyRepository _repository;

        public UpdateVocabularyCommandHandler(IVocabularyRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateVocabularyCommand request, CancellationToken cancellationToken)
        {
            var vocab = await _repository.GetByIdAsync(request.Id);
            if (vocab == null) return false;

            // Bơm Chakra mới vào thực thể cũ
            vocab.Word = request.Word;
            vocab.Reading = request.Reading;
            vocab.Romaji = WanaKana.ToRomaji(request.Reading).ToLower();
            vocab.Meaning = request.Meaning;
            vocab.JlptLevel = request.JlptLevel;
            vocab.Textbook = request.Textbook;
            vocab.Lesson = request.Lesson;
            vocab.ExampleSentence = request.ExampleSentence;
            vocab.ExampleTranslation = request.ExampleTranslation;

            await _repository.UpdateAsync(vocab);
            return true;
        }
    }
}
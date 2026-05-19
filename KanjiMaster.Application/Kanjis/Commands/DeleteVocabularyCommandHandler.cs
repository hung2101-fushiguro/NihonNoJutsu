using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class DeleteVocabularyCommandHandler : IRequestHandler<DeleteVocabularyCommand, bool>
    {
        private readonly IVocabularyRepository _repository;

        public DeleteVocabularyCommandHandler(IVocabularyRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteVocabularyCommand request, CancellationToken cancellationToken)
        {
            var vocab = await _repository.GetByIdAsync(request.Id);
            if (vocab == null) return false;

            await _repository.DeleteAsync(vocab);
            return true;
        }
    }
}
using KanjiMaster.Domain.Interfaces;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Commands
{
    public class DeleteKanjiCommandHandler : IRequestHandler<DeleteKanjiCommand, bool>
    {
        private readonly IKanjiRepository _kanjiRepository;

        public DeleteKanjiCommandHandler(IKanjiRepository kanjiRepository)
        {
            _kanjiRepository = kanjiRepository;
        }

        public async Task<bool> Handle(DeleteKanjiCommand request, CancellationToken cancellationToken)
        {
            var kanji = await _kanjiRepository.GetByIdAsync(request.Id);
            if (kanji == null) return false;

            await _kanjiRepository.DeleteAsync(request.Id);
            return true;
        }
    }
}
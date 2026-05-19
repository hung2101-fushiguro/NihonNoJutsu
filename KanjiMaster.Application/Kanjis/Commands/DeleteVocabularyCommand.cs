using MediatR;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class DeleteVocabularyCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
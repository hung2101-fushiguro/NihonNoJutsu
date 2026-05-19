using MediatR;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class UpdateVocabularyCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Word { get; set; } = string.Empty;
        public string Reading { get; set; } = string.Empty;
        public string Meaning { get; set; } = string.Empty;
        public int JlptLevel { get; set; }
        public string? Textbook { get; set; }
        public string? Lesson { get; set; }
        public string? ExampleSentence { get; set; }
        public string? ExampleTranslation { get; set; }
    }
}
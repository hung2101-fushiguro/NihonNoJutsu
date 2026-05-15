namespace KanjiMaster.Application.DTOs
{
    public class VocabularyDto
    {
        public required string Word { get; set; }
        public required string Reading { get; set; }
        public required string Romaji { get; set; }
        public required string Meaning { get; set; }
    }
}
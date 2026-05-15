namespace KanjiMaster.Application.DTOs
{
    public class KanjiDto
    {
        // Unique identifier
        public int Id { get; set; }

        // The Kanji character to display on UI
        public required string Character { get; set; }

        // Vietnamese meaning
        public required string Meaning { get; set; }

        // Sino-Vietnamese reading
        public string? SinoVietnamese { get; set; }
        public string? Onyomi { get; set; }
        public string? Kunyomi { get; set; }
        // Difficulty level
        public int JlptLevel { get; set; }
        public List<VocabularyDto> Vocabularies { get; set; } = new List<VocabularyDto>();
        public List<RadicalDto> Radicals { get; set; } = new List<RadicalDto>();
    }
}
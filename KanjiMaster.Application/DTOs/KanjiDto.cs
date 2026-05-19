using System.Collections.Generic;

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

        // Total number of strokes to draw the character
        public int StrokeCount { get; set; }

        // The memorization hint for the students
        public string? Hint { get; set; }

        public List<VocabularyDto> Vocabularies { get; set; } = new List<VocabularyDto>();

        public List<RadicalDto> Radicals { get; set; } = new List<RadicalDto>();
    }
}
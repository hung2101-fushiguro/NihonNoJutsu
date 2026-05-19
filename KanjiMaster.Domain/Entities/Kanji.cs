using System.Collections.Generic;

namespace KanjiMaster.Domain.Entities
{
    public class Kanji
    {
        public int Id { get; set; }

        // The actual Japanese character (e.g., '学')
        public required string Character { get; set; }

        // Sino-Vietnamese reading (Hán Việt)
        public string? SinoVietnamese { get; set; }

        // Core meaning of the Kanji
        public required string Meaning { get; set; }

        // Onyomi reading (Chinese reading)
        public string? Onyomi { get; set; }

        // Kunyomi reading (Japanese reading)
        public string? Kunyomi { get; set; }

        // JLPT Level (1 to 5, where 5 is N5)
        public int JlptLevel { get; set; }

        // Total number of strokes to draw the character
        public int StrokeCount { get; set; }
        // Optional hint or mnemonic to help remember the Kanji
        public string? Hint { get; set; }
        public ICollection<KanjiVocabulary> KanjiVocabularies { get; set; } = new List<KanjiVocabulary>();
        public ICollection<KanjiRadical> KanjiRadicals { get; set; } = new List<KanjiRadical>();
    }
}
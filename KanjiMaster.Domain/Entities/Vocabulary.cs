using System.Collections.Generic;

namespace KanjiMaster.Domain.Entities
{
    public class Vocabulary
    {
        // Primary key
        public int Id { get; set; }

        // The actual word, e.g., "学生"
        public required string Word { get; set; }

        // The kana reading, e.g., "がくせい"
        public required string Reading { get; set; }

        // The romaji mapping for search engine, e.g., "gakusei"
        public required string Romaji { get; set; }

        // Vietnamese meaning, e.g., "Học sinh"
        public required string Meaning { get; set; }

        // Navigation property
        public ICollection<KanjiVocabulary> KanjiVocabularies { get; set; } = new List<KanjiVocabulary>();
    }
}
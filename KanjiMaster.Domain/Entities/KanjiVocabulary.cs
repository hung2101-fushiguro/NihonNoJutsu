namespace KanjiMaster.Domain.Entities
{
    // Join entity for Many-to-Many relationship between Kanji and Vocabulary
    public class KanjiVocabulary
    {
        public int KanjiId { get; set; }
        public Kanji Kanji { get; set; } = null!;

        public int VocabularyId { get; set; }
        public Vocabulary Vocabulary { get; set; } = null!;
    }
}
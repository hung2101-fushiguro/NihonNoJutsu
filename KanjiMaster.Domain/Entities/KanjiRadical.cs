namespace KanjiMaster.Domain.Entities
{
    // Join entity representing the Many-to-Many relationship between Kanji and Radical
    public class KanjiRadical
    {
        public int KanjiId { get; set; }
        public Kanji Kanji { get; set; } = null!;

        public int RadicalId { get; set; }
        public Radical Radical { get; set; } = null!;
    }
}
namespace KanjiMaster.Domain.Entities
{
    public class Radical
    {
        // Primary key for the Radical entity
        public int Id { get; set; }

        // The actual radical character
        public required string Character { get; set; }

        // Meaning of the radical
        public required string Meaning { get; set; }

        // Sino-Vietnamese meaning of the radical
        public string? SinoVietnamese { get; set; }

        // Total number of strokes
        public int StrokeCount { get; set; }
        public ICollection<KanjiRadical> KanjiRadicals { get; set; } = new List<KanjiRadical>();
    }
}
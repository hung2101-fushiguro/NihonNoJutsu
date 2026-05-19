namespace KanjiMaster.Application.DTOs
{
    public class VocabularyDto
    {
        public int Id { get; set; }
        public required string Word { get; set; }
        public required string Reading { get; set; }
        public required string Romaji { get; set; }
        public required string Meaning { get; set; }
        public string? ExampleSentence { get; set; }
        public string? ExampleTranslation { get; set; }
        public int JlptLevel { get; set; } = 5;
        // Tên giáo trình (vd: "Minna no Nihongo", "Mimikara Oboeru", "Somatome"...)
        public string? Textbook { get; set; }
        // Bài học
        public string? Lesson { get; set; }
    }
}
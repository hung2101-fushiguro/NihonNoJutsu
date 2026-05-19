using MediatR;

namespace KanjiMaster.Application.Vocabularies.Commands
{
    public class CreateVocabularyCommand : IRequest<int>
    {
        public string Word { get; set; } = string.Empty;
        public string Reading { get; set; } = string.Empty;
        public string Meaning { get; set; } = string.Empty;
        public string? ExampleSentence { get; set; }
        public string? ExampleTranslation { get; set; }
        public int JlptLevel { get; set; } = 5;

        // Tên giáo trình (vd: "Minna no Nihongo", "Mimikara Oboeru", "Somatome"...)
        public string? Textbook { get; set; }

        // Bài học - Dùng chuỗi để linh hoạt (vd: "1", "Bài 1", "Unit 2", "Tuần 1-Ngày 1")
        public string? Lesson { get; set; }
    }
}
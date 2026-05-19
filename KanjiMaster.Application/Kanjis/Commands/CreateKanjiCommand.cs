using MediatR;

namespace KanjiMaster.Application.Kanjis.Commands
{
    public class CreateKanjiCommand : IRequest<int>
    {
        public string Character { get; set; } = string.Empty;
        public string Meaning { get; set; } = string.Empty;
        public string? SinoVietnamese { get; set; }
        public string? Onyomi { get; set; }
        public string? Kunyomi { get; set; }
        public int JlptLevel { get; set; }
        public int StrokeCount { get; set; }
        public string? Hint { get; set; }

        // ── MỚI: Danh sách Id của các bộ thủ cấu thành ──
        public List<int> RadicalIds { get; set; } = new();
        public List<int> VocabularyIds { get; set; } = new List<int>();
    }
}
using System.Collections.Generic;

namespace KanjiMaster.Application.DTOs
{
    public class RomajiBreakdownDto
    {
        // "学生"
        public required string Word { get; set; }

        // "がくせい"
        public required string Reading { get; set; }

        // "gakusei"
        public required string Romaji { get; set; }

        // "Học sinh, Sinh viên"
        public required string Meaning { get; set; }

        // The list of decomposed Kanjis: [学, 生]
        public List<KanjiDto> BrokenDownKanjis { get; set; } = new List<KanjiDto>();
    }
}
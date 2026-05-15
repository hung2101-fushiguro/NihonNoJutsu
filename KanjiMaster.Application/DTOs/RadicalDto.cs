namespace KanjiMaster.Application.DTOs
{
    public class RadicalDto
    {
        public int Id { get; set; }
        public required string Character { get; set; }
        public required string Meaning { get; set; }
        public string? SinoVietnamese { get; set; }
        public int StrokeCount { get; set; }
    }
}
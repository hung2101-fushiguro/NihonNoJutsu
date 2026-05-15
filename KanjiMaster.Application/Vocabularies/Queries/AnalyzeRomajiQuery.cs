using KanjiMaster.Application.DTOs;
using MediatR;

namespace KanjiMaster.Application.Vocabularies.Queries
{
    public class AnalyzeRomajiQuery : IRequest<RomajiBreakdownDto?>
    {
        public required string Romaji { get; set; }
    }
}
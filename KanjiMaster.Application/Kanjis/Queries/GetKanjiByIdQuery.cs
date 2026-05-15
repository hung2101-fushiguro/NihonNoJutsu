using KanjiMaster.Application.DTOs;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    // Signal asking for a specific Kanji by its Id
    public class GetKanjiByIdQuery : IRequest<KanjiDto?>
    {
        public int Id { get; set; }
    }
}
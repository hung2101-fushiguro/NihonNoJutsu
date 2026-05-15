using System.Collections.Generic;
using KanjiMaster.Application.DTOs;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    // The query object carrying the search term from the user
    public class SearchKanjisQuery : IRequest<IEnumerable<KanjiDto>>
    {
        public required string SearchTerm { get; set; }
    }
}
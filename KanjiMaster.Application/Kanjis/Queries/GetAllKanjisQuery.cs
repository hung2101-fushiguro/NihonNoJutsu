using System.Collections.Generic;
using KanjiMaster.Application.DTOs;
using MediatR;

namespace KanjiMaster.Application.Kanjis.Queries
{
    // This is the signal. It implements IRequest, telling MediatR that it expects a list of KanjiDto back.
    public class GetAllKanjisQuery : IRequest<IEnumerable<KanjiDto>>
    {
        // No parameters needed for getting all Kanjis right now.
        // Later, we can add pagination parameters here (e.g., PageNumber, PageSize).
    }
}
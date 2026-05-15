using System.Collections.Generic;
using KanjiMaster.Application.DTOs;
using MediatR;

namespace KanjiMaster.Application.Radicals.Queries
{
    public class GetAllRadicalsQuery : IRequest<IEnumerable<RadicalDto>>
    {
    }
}
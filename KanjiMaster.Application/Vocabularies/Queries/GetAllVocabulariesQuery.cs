using KanjiMaster.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace KanjiMaster.Application.Vocabularies.Queries
{
    public class GetAllVocabulariesQuery : IRequest<List<VocabularyDto>> { }
}

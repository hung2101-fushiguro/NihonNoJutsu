using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace KanjiMaster.Application.Vocabularies.Queries
{
    public class GetAllVocabulariesQueryHandler : IRequestHandler<GetAllVocabulariesQuery, List<VocabularyDto>>
    {
        private readonly IVocabularyRepository _repository;

        public GetAllVocabulariesQueryHandler(IVocabularyRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VocabularyDto>> Handle(GetAllVocabulariesQuery request, CancellationToken cancellationToken)
        {
            var vocabularies = await _repository.GetAllAsync();
            return vocabularies.Select(v => new VocabularyDto
            {
                Id = v.Id,
                Word = v.Word,
                Reading = v.Reading,
                Romaji = v.Romaji,
                Meaning = v.Meaning
            }).ToList();
        }
    }
}

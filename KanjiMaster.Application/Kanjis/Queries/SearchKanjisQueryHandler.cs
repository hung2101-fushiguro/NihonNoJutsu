using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KanjiMaster.Application.DTOs;
using KanjiMaster.Domain.Interfaces;
using MediatR;
using WanaKanaShaapu;

namespace KanjiMaster.Application.Kanjis.Queries
{
    public class SearchKanjisQueryHandler : IRequestHandler<SearchKanjisQuery, IEnumerable<KanjiDto>>
    {
        private readonly IKanjiRepository _repository;

        public SearchKanjisQueryHandler(IKanjiRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<KanjiDto>> Handle(SearchKanjisQuery request, CancellationToken cancellationToken)
        {
            var rawQuery = request.SearchTerm?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(rawQuery))
            {
                return Enumerable.Empty<KanjiDto>();
            }

            var romajiQuery = WanaKana.ToRomaji(rawQuery).ToLower();
            var lowerQuery = rawQuery.ToLower();

            var allKanjis = await _repository.GetAllAsync();

            var filteredKanjis = allKanjis.Where(k =>
                (k.Character != null && k.Character.Contains(rawQuery)) ||
                (k.Meaning != null && k.Meaning.ToLower().Contains(lowerQuery)) ||
                (k.SinoVietnamese != null && k.SinoVietnamese.ToLower().Contains(lowerQuery)) ||

                // Sử dụng đòn đánh chuẩn xác thay vì Contains diện rộng
                IsExactReadingMatch(k.Onyomi, romajiQuery) ||
                IsExactReadingMatch(k.Kunyomi, romajiQuery)
            );

            return filteredKanjis.Select(k => new KanjiDto
            {
                Id = k.Id,
                Character = k.Character,
                Meaning = k.Meaning,
                SinoVietnamese = k.SinoVietnamese,
                Onyomi = k.Onyomi,
                Kunyomi = k.Kunyomi,
                JlptLevel = k.JlptLevel,
                StrokeCount = k.StrokeCount,
                Hint = k.Hint
            });
        }

        // THUẬT SO SÁNH TUYỆT ĐỐI (EXACT MATCH)
        private bool IsExactReadingMatch(string? readingString, string query)
        {
            if (string.IsNullOrWhiteSpace(readingString)) return false;

            // 1. Chém đứt chuỗi dựa trên dấu phẩy và khoảng trắng (VD: "ichi, itsu" -> ["ichi", "itsu"])
            var parts = readingString.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                // 2. Thanh tẩy các dấu thừa như gạch ngang (-bi) hoặc dấu chấm (hito.tsu) để so sánh
                var cleanPart = part.Replace("-", "").Replace(".", "").ToLower();

                // 3. Khóa mục tiêu: CHỈ LẤY KHI GIỐNG HỆT NHAU
                if (cleanPart == query)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
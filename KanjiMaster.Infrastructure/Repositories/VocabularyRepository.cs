using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KanjiMaster.Domain.Entities;
using KanjiMaster.Domain.Interfaces;
using KanjiMaster.Infrastructure.Data;

namespace KanjiMaster.Infrastructure.Repositories
{
    public class VocabularyRepository : IVocabularyRepository
    {
        private readonly ApplicationDbContext _context;

        public VocabularyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Vocabulary?> GetByRomajiAsync(string romaji)
        {
            var lowerRomaji = romaji.ToLower();

            // Bring the Vocabulary, and also INCLUDE the bridge table, and INCLUDE the Kanjis inside
            return await _context.Vocabularies
                .Include(v => v.KanjiVocabularies)
                    .ThenInclude(kv => kv.Kanji)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Romaji.ToLower() == lowerRomaji);
        }
    }
}
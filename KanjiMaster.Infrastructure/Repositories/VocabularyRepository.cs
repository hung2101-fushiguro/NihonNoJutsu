using System.Collections.Generic;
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

        public async Task<IEnumerable<Vocabulary>> GetAllAsync()
        {
            // Lệnh càn quét toàn bộ bảng Vocabularies
            return await _context.Vocabularies.ToListAsync();
        }

        // THUẬT GHI MỚI: Bổ sung chiêu thức AddAsync để hoàn thành Khế ước
        public async Task AddAsync(Vocabulary vocabulary)
        {
            await _context.Vocabularies.AddAsync(vocabulary);
            await _context.SaveChangesAsync(); // Đóng ấn, lưu thẳng xuống Long Mạch
        }
        public async Task<Vocabulary?> GetByIdAsync(int id)
        {
            return await _context.Vocabularies.FindAsync(id);
        }

        public async Task UpdateAsync(Vocabulary vocabulary)
        {
            _context.Vocabularies.Update(vocabulary);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Vocabulary vocabulary)
        {
            _context.Vocabularies.Remove(vocabulary);
            await _context.SaveChangesAsync();
        }
    }
}
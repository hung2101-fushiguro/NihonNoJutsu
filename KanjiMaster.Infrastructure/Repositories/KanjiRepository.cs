using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KanjiMaster.Domain.Entities;
using KanjiMaster.Domain.Interfaces;
using KanjiMaster.Infrastructure.Data;
using System.Linq;
using WanaKanaShaapu; // ẤN CHÚ MỚI ĐÃ ĐƯỢC KÍCH HOẠT

namespace KanjiMaster.Infrastructure.Repositories
{
    public class KanjiRepository : IKanjiRepository
    {
        private readonly ApplicationDbContext _context;

        public KanjiRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Kanji?> GetByIdAsync(int id)
        {
            return await _context.Kanjis
                .Include(k => k.KanjiVocabularies)
                    .ThenInclude(kv => kv.Vocabulary)
                .Include(k => k.KanjiRadicals)
                    .ThenInclude(kr => kr.Radical)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task<IEnumerable<Kanji>> GetAllAsync()
        {
            return await _context.Kanjis.AsNoTracking().ToListAsync();
        }

        public async Task AddAsync(Kanji kanji)
        {
            _context.Kanjis.Add(kanji);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Kanji kanji)
        {
            // EF Core tự theo dõi entity, chỉ cần đánh dấu là đã thay đổi
            _context.Entry(kanji).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var kanji = await _context.Kanjis.FindAsync(id);
            if (kanji != null)
            {
                _context.Kanjis.Remove(kanji);
                await _context.SaveChangesAsync();
            }
        }

        // TẦNG 3: LỤC NHÃN ĐA CHIỀU (TÌM KIẾM TUYỆT ĐỐI)
        public async Task<IEnumerable<Kanji>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            // 1. Chữ gốc người dùng gõ (viết thường)
            var lowerTerm = searchTerm.ToLower().Trim();

            // 2. Dịch mọi loại chữ (Hiragana/Katakana) sang Romaji bằng WanaKana
            // Ví dụ: "みず" -> "mizu", "ミズ" -> "mizu"
            var romajiTerm = WanaKana.ToRomaji(searchTerm).ToLower().Trim();

            return await _context.Kanjis
                .AsNoTracking()
                .Where(k =>
                    // Tìm bằng chữ gốc ở Kanji, Hán Việt, Ý nghĩa
                    k.Character.Contains(lowerTerm) ||
                    k.Meaning.ToLower().Contains(lowerTerm) ||
                    (k.SinoVietnamese != null && k.SinoVietnamese.ToLower().Contains(lowerTerm)) ||

                    // Lục tìm Âm On / Kun trong DB bằng từ khóa Romaji đã dịch
                    (k.Onyomi != null && k.Onyomi.ToLower().Contains(romajiTerm)) ||
                    (k.Kunyomi != null && k.Kunyomi.ToLower().Contains(romajiTerm))
                )
                .ToListAsync();
        }
        public async Task AddWithRadicalsAsync(Kanji kanji, List<int> radicalIds)
        {
            // Bước 1: Lưu Kanji trước để EF Core tạo ra Id
            _context.Kanjis.Add(kanji);
            await _context.SaveChangesAsync();

            // Bước 2: Dùng Id vừa tạo để tạo các dòng trong bảng trung gian KanjiRadicals
            foreach (var radicalId in radicalIds)
            {
                _context.KanjiRadicals.Add(new KanjiRadical
                {
                    KanjiId = kanji.Id,
                    RadicalId = radicalId
                });
            }
            await _context.SaveChangesAsync();
        }

        public async Task UpdateWithRadicalsAsync(Kanji kanji, List<int> radicalIds)
        {
            // Bước 1: Cập nhật thông tin Kanji
            _context.Entry(kanji).State = EntityState.Modified;

            // Bước 2: Xóa toàn bộ bộ thủ cũ của Kanji này
            var oldRadicals = _context.KanjiRadicals
                .Where(kr => kr.KanjiId == kanji.Id);
            _context.KanjiRadicals.RemoveRange(oldRadicals);

            // Bước 3: Thêm bộ thủ mới
            foreach (var radicalId in radicalIds)
            {
                _context.KanjiRadicals.Add(new KanjiRadical
                {
                    KanjiId = kanji.Id,
                    RadicalId = radicalId
                });
            }
            await _context.SaveChangesAsync();
        }
    }
}
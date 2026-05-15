using System.Collections.Generic;
using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;

namespace KanjiMaster.Domain.Interfaces
{
    public interface IKanjiRepository
    {
        Task<Kanji?> GetByIdAsync(int id);
        Task<IEnumerable<Kanji>> GetAllAsync();
        Task AddAsync(Kanji kanji);
        Task UpdateAsync(Kanji kanji);
        Task DeleteAsync(int id);
        Task<IEnumerable<Kanji>> SearchAsync(string searchTerm);

        // ── MỚI: Thêm/Sửa Kanji kèm theo bộ thủ ──
        Task AddWithRadicalsAsync(Kanji kanji, List<int> radicalIds);
        Task UpdateWithRadicalsAsync(Kanji kanji, List<int> radicalIds);
    }
}
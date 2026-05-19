using System.Collections.Generic;
using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;

namespace KanjiMaster.Domain.Interfaces
{
    public interface IVocabularyRepository
    {
        // Search exactly for a vocabulary by its Romaji reading
        Task<Vocabulary?> GetByRomajiAsync(string romaji);

        // THUẬT TRIỆU HỒI MỚI: Lấy toàn bộ băng đạn từ vựng lên cho Admin chọn
        Task<IEnumerable<Vocabulary>> GetAllAsync();
        Task AddAsync(Vocabulary vocabulary);
        Task<Vocabulary?> GetByIdAsync(int id);
        Task UpdateAsync(Vocabulary vocabulary);
        Task DeleteAsync(Vocabulary vocabulary);
    }
}
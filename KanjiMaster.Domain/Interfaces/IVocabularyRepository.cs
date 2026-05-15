using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;

namespace KanjiMaster.Domain.Interfaces
{
    public interface IVocabularyRepository
    {
        // Search exactly for a vocabulary by its Romaji reading
        Task<Vocabulary?> GetByRomajiAsync(string romaji);
    }
}
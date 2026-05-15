using System.Collections.Generic;
using System.Threading.Tasks;
using KanjiMaster.Domain.Entities;

namespace KanjiMaster.Domain.Interfaces
{
    public interface IRadicalRepository
    {
        // Get all radicals, ordered by stroke count
        Task<IEnumerable<Radical>> GetAllAsync();
    }
}
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KanjiMaster.Domain.Entities;
using KanjiMaster.Domain.Interfaces;
using KanjiMaster.Infrastructure.Data;

namespace KanjiMaster.Infrastructure.Repositories
{
    public class RadicalRepository : IRadicalRepository
    {
        private readonly ApplicationDbContext _context;

        public RadicalRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Radical>> GetAllAsync()
        {
            // Order by StrokeCount first, then by Id
            return await _context.Radicals
                .AsNoTracking()
                .OrderBy(r => r.StrokeCount)
                .ThenBy(r => r.Id)
                .ToListAsync();
        }
    }
}
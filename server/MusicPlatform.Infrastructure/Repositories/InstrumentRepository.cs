using Microsoft.EntityFrameworkCore;
using MusicPlatform.Domain.Entities;
using MusicPlatform.Domain.Interfaces;
using MusicPlatform.Infrastructure.Persistence;

namespace MusicPlatform.Infrastructure.Repositories
{
    public class InstrumentRepository : IInstrumentRepository
    {


        private readonly ApplicationDbContext _context;

        public InstrumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Instrument instrument)
        {
            await _context.Instruments.AddAsync(instrument);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Instrument>> GetAllAsync()
        {
            return await _context.Instruments.ToListAsync();
        }

        public async Task<Instrument?> GetByIdAsync(Guid id)
        {
            return await _context.Instruments.FindAsync(id);
        }
    }
}

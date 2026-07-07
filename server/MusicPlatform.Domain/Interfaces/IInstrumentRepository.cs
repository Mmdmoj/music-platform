using MusicPlatform.Domain.Entities;

namespace MusicPlatform.Domain.Interfaces
{
    public interface IInstrumentRepository
    {
        Task<IEnumerable<Instrument>> GetAllAsync();
        Task<Instrument?> GetByIdAsync(Guid id);
        Task AddAsync(Instrument instrument);
    }
}

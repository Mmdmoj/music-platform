using MusicPlatform.Application.DTOs;
using MusicPlatform.Domain.Entities;
using MusicPlatform.Domain.Interfaces;

namespace MusicPlatform.Application.Services
{
    public class InstrumentService : IInstrumentService
    {

        private readonly IInstrumentRepository _repository;

        public InstrumentService (IInstrumentRepository repository)
        {
            _repository = repository;
        }

        public async Task<InstrumentDto> CreateAsync(CreateInstrumentDto dto)
        {
            var instrument = new Instrument
            {
                Title = dto.Title,
                Description = dto.Description,
                Stock = dto.Stock,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                IsActive = true
            };

            await _repository.AddAsync(instrument);

            return new InstrumentDto
            {
                Id = instrument.Id,
                Title = instrument.Title,
                Description = instrument.Description,
                Price = instrument.Price,
                CategoryId = instrument.CategoryId,
                Stock = instrument.Stock,
                IsActive = instrument.IsActive
            };
        }

        public async Task<IEnumerable<InstrumentDto>> GetAllAsync()
        {
            var instrument = await _repository.GetAllAsync();

            return instrument.Select(i => new InstrumentDto
            {
                Id = i.Id,
                CategoryId = i.CategoryId,
                Description = i.Description,
                Title = i.Title,
                Stock = i.Stock,
                Price = i.Price,
                IsActive = i.IsActive,
            });
        }
    }
}

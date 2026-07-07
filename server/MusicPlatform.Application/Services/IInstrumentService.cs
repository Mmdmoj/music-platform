using MusicPlatform.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlatform.Application.Services
{
    public interface IInstrumentService
    {
        Task<IEnumerable<InstrumentDto>> GetAllAsync();
        Task<InstrumentDto> CreateAsync(CreateInstrumentDto dto);
    }
}

using MusicPlatform.Domain.Common;

namespace MusicPlatform.Domain.Entities
{
    public class InstrumentCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Instrument> Instruments { get; set; } = new List<Instrument>();
    }
}

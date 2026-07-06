using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Interfaces;

namespace MusicPlatform.Domain.Entities
{
    public class Instrument : BaseEntity, IPurchasable
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Stock { get; set; }
        public Guid SellerId { get; set; }
        public Guid CategoryId { get; set; }
        public InstrumentCategory Category { get; set; } 
    }
}

using MusicPlatform.Domain.Common;

namespace MusicPlatform.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Guid InstrumentId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public Order Order { get; set; }
        public Instrument Instrument { get; set; }
    }
}

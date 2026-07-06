using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Enums;

namespace MusicPlatform.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Total { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}

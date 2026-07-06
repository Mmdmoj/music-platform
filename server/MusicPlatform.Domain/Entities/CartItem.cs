using MusicPlatform.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlatform.Domain.Entities
{
    public class CartItem : BaseEntity
    {
        public Guid CartId { get; set; }
        public Guid InstrumentId { get; set; }
        public int Quantity { get; set; }
        public Cart Cart { get; set; }
        public Instrument Instrument { get; set; }
    }
}

using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Enums;

namespace MusicPlatform.Domain.Entities
{
    public class Review : BaseEntity
    {
        public Guid UserId { get; set; }
        public ReviewTargetType TargetType { get; set; }
        public Guid TargetId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}

using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Enums;

namespace MusicPlatform.Domain.Entities
{
    public class TeachingSession : BaseEntity
    {
        public Guid TeacherId { get; set; }
        public Guid UserId { get; set; }
        public Mode SessionType { get; set; }
        public DateTime ScheduledAt { get; set; }
        public SessionStatus Status { get; set; }
    }
}

using MusicPlatform.Domain.Common;

namespace MusicPlatform.Domain.Entities
{
    public class TeacherProfile : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Bio { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
    }
}

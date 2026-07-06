using MusicPlatform.Domain.Common;

namespace MusicPlatform.Domain.Entities
{
    public class CourseEnrollment : BaseEntity
    {
        public Guid CourseId { get; set; }

        public Guid UserId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public Course Course { get; set; }
    }
}

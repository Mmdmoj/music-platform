using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Enums;
using MusicPlatform.Domain.Interfaces;

namespace MusicPlatform.Domain.Entities
{
    public class Course : BaseEntity, IPurchasable
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; } = string.Empty;
        public Mode Mode { get; set; }
        public Guid CategoryId { get; set; }
        public Guid TeacherId { get; set; }
        public CourseCategory Category {  get; set; }
        public ICollection<CourseLesson> Lessons {  get; set; } = new List<CourseLesson>();
        public ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
    }
}

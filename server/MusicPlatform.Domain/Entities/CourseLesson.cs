using MusicPlatform.Domain.Common;

namespace MusicPlatform.Domain.Entities
{
    public class CourseLesson : BaseEntity
    {
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public Course Course { get; set; }
    }
}

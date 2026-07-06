using MusicPlatform.Domain.Common;
using MusicPlatform.Domain.Enums;

namespace MusicPlatform.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public Guid? TeachingSessionId { get; set; }
        public Guid? OrderId { get; set; }
        public Guid? CourseEnrollmentId { get; set; }
        public Order? Order { get; set; }
        public CourseEnrollment? CourseEnrollment { get; set; }
        public TeachingSession? TeachingSession { get; set; }

    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Domain.Entities;
using MusicPlatform.Infrastructure.Identity;

namespace MusicPlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser , IdentityRole<Guid>, Guid>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Instrument>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Course>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(i => i.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);

        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<CourseCategory> CourseCategories { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<CourseLesson> CourseLessons { get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<InstrumentCategory> InstrumentCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<TeacherProfile> TeacherProfiles { get; set;}
        public DbSet<TeachingSession> TeachingSessions { get; set;}
    }
}

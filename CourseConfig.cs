using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentManagement
{
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Course Name
            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // Description
            builder.Property(c => c.Description)
                   .HasMaxLength(500);

            // Duration
            builder.Property(c => c.DurationInHours)
                   .IsRequired();

            // Instructor Relationship
            // One Instructor -> Many Courses
            builder.HasOne(c => c.Instructor)
                   .WithMany(i => i.Courses)
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Many-to-Many Relationship
            // Student <-> Course
            builder.HasMany(c => c.Students)
                   .WithMany(s => s.Courses)
                   .UsingEntity(j => j.ToTable("StudentCourses"));

            builder.ToTable("Courses");
        }
    }
}
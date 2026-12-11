using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasIndex(x => new { x.StudentId, x.GroupId, x.LessonDate }).IsUnique();

        builder.HasOne(x => x.Student).WithMany(s => s.Attendances)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Group).WithMany()
            .HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
    }
}

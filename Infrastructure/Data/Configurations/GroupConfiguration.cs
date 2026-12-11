using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Groups>
{
    public void Configure(EntityTypeBuilder<Groups> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Room).IsRequired().HasMaxLength(50);
        builder.Property(x => x.MaxStudents).HasDefaultValue(15);

        builder.HasOne(x => x.Course).WithMany(c => c.Groups)
            .HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Mentor).WithMany(m => m.Groups)
            .HasForeignKey(x => x.MentorId).OnDelete(DeleteBehavior.Restrict);
    }
}

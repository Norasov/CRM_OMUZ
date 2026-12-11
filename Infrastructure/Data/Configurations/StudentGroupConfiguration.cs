using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class StudentGroupConfiguration : IEntityTypeConfiguration<StudentGroup>
{
    public void Configure(EntityTypeBuilder<StudentGroup> builder)
    {
        builder.HasIndex(x => new { x.StudentId, x.GroupId }).IsUnique();

        builder.HasOne(x => x.Student).WithMany(s => s.StudentGroups)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Group).WithMany(g => g.StudentGroupss)
            .HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}

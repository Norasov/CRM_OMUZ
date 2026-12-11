using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.ForMonth).IsRequired().HasMaxLength(7);
        builder.Property(x => x.Comment).HasMaxLength(500);
        builder.HasIndex(x => new { x.StudentId, x.GroupId, x.ForMonth });

        builder.HasOne(x => x.Student).WithMany(s => s.Payments)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Group).WithMany()
            .HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
    }
}

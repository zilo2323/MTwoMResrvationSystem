using MTwoMResrvationSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MTwoMResrvationSystem.Infrastructure.Data.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.Property(l => l.BorrowedBy)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(l => l.Asset)
            .WithMany()
            .HasForeignKey(l => l.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

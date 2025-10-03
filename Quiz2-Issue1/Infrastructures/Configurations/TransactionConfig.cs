
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Infrastructures.Configurations;

public class TransactionConfig : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(t => t.TransactionId);

        builder.Property(t => t.SourceCardNumber)
            .IsRequired()
            .HasMaxLength(16)
            .IsFixedLength(true);

        builder.Property(t => t.DestinationCardNumber)
            .IsRequired()
            .HasMaxLength(16)
            .IsFixedLength(true);

        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.TransactionDate)
            .IsRequired();

        builder.Property(t => t.IsSuccessful)
            .IsRequired();

    }
    
}



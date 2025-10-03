using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Infrastructures.Configurations;


public class CardConfig : IEntityTypeConfiguration<Card>
{

    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards");
        builder.HasKey(c => c.CardId);

        builder.Property(c => c.CardNumber)
            .IsRequired()
            .HasMaxLength(16)
            .IsFixedLength(true);

        builder.HasIndex(c => c.CardNumber)
            .IsUnique();

        builder.Property(c => c.HolderName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Balance)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(c => c.IsActive)
            .IsRequired();

        builder.Property(c => c.Password)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.FailedAttempts)
            .IsRequired();

        //builder.HasMany<Transaction>()
        //    .WithOne(c => c.SourceCard)
        //          .HasForeignKey(t => t.SourceCardNumber)
        //          .OnDelete(DeleteBehavior.Cascade);

        //builder.HasMany<Transaction>()
        //   .WithOne(c => c.DestinationCard)
        //         .HasForeignKey(t => t.DestinationCardNumber)
        //         .OnDelete(DeleteBehavior.Cascade);


        builder.HasData(new List<Card>()
        {
            new Card () { CardId = 1, CardNumber = "1234123412341234", Password = "1234", HolderName = "Ghazal",
                    Balance = 100, IsActive = true},

            new Card () { CardId = 2, CardNumber = "4321432143214321", Password = "4321", HolderName = "Mersedeh",
                    Balance = 5, IsActive = true},

            new Card () { CardId = 3, CardNumber = "1122112211221122", Password = "1122", HolderName = "Melody",
                    Balance = 50, IsActive = false}
        });


    }
}




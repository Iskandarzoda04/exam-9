using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BorrowConfiguration : IEntityTypeConfiguration<Borrow>
{
    public void Configure(EntityTypeBuilder<Borrow> builder)
    {
        builder.ToTable("Borrows");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BorrowDate)
            .IsRequired();

        builder.Property(x => x.ReturnDate)
            .IsRequired(false);

    
        builder.HasOne(x => x.Book)
            .WithMany(x => x.Borrows)
            .HasForeignKey(x => x.BookId);

        builder.HasOne(x => x.Member)
            .WithMany(x => x.Borrows)
            .HasForeignKey(x => x.MemberId);
    }
}
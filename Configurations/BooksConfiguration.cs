using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dashboard.Entities;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);
        builder.HasOne(b => b.Theme)
           .WithMany(t => t.Books)
           .HasForeignKey(b => b.IdThemes);
        builder.HasOne(b => b.Category)
           .WithMany(c => c.Books)
           .HasForeignKey(b => b.IdCategory);
        builder.HasOne(b => b.Author)
           .WithMany(a => a.Books)
           .HasForeignKey(b => b.IdAuthor);
        builder.HasOne(b => b.Press)
           .WithMany(p => p.Books)
           .HasForeignKey(b => b.IdPress);
    }
}
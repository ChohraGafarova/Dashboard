using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dashboard.Entities;

namespace Dashboard.Configurations
{
    public class SCardsConfiguration : IEntityTypeConfiguration<SCards>
    {
        public void Configure(EntityTypeBuilder<SCards> builder)
        {
            builder.HasKey(sc => sc.Id);
            builder.HasOne(sc => sc.Student)
                .WithMany(s => s.SCards)
                .HasForeignKey(sc => sc.IdStudent);
            builder.HasOne(sc => sc.Book)
                .WithMany(b => b.SCards)
                .HasForeignKey(sc => sc.IdBook);
            builder.HasOne(sc => sc.Lib)
                .WithMany(l => l.SCards)
                .HasForeignKey(sc => sc.IdLib);
        }
    }
}
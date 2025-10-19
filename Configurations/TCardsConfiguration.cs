using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dashboard.Entities;

namespace Dashboard.Configurations
{
    public class TCardsConfiguration : IEntityTypeConfiguration<TCards>
    {
        public void Configure(EntityTypeBuilder<TCards> builder)
        {
            builder.HasKey(tc => tc.Id);
            builder.HasOne(tc => tc.Teacher)
                .WithMany(t => t.TCards)
                .HasForeignKey(tc => tc.IdTeacher);
            builder.HasOne(tc => tc.Book)
                .WithMany(b => b.TCards)
                .HasForeignKey(tc => tc.IdBook);
            builder.HasOne(tc => tc.Lib)
                .WithMany(l => l.TCards)
                .HasForeignKey(tc => tc.IdLib);
        }
    }
}
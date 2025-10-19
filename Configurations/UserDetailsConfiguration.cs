using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dashboard.Entities;

public class UserDetailsConfiguration : IEntityTypeConfiguration<UserDetail>
{
    public void Configure(EntityTypeBuilder<UserDetail> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.FirstName)
          .IsRequired()
          .HasMaxLength(50);

        builder.Property(d => d.LastName)
          .IsRequired()
          .HasMaxLength(50);

        builder.Property(d => d.Email)
          .IsRequired()
          .HasMaxLength(100);

        builder.HasOne(u => u.User)
          .WithOne(ud => ud.UserDetails);
    }         
}
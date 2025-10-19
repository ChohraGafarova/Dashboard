using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dashboard.Entities;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
           .IsRequired()
           .HasMaxLength(100);

        builder.Property(u => u.Password)
           .IsRequired()
           .HasMaxLength(100);

        builder.Property(u => u.Role)
           .IsRequired()
           .HasMaxLength(50);

        builder.HasOne(u => u.UserDetails)
           .WithOne(ud => ud.User)
           .HasForeignKey<UserDetail>(ud => ud.UserId);
    }
}
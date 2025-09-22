using Linkup.domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linkup.infrastructure.EfMapping;

public class UserAuthConfiguration:IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u=>u.Fullname).HasColumnName("fullname").IsRequired();
        builder.Property(u=>u.Username).HasColumnName("username").IsRequired();
        builder.HasIndex(u => u.Username).IsUnique();
        builder.Property(u=>u.Email).HasColumnName("email").IsRequired();
        builder.Property(u=>u.IsEmailVerified).HasColumnName("is_email_verified").IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u=>u.ImageUrl).HasColumnName("image_url").IsRequired();
        builder.Property(u=>u.Password).HasColumnName("password").IsRequired();
        builder.Property(u=>u.Role).HasColumnName("role").IsRequired();
        builder.Property(u=>u.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(u=>u.UpdatedAt).HasColumnName("updated_at").IsRequired();
        
    }
}
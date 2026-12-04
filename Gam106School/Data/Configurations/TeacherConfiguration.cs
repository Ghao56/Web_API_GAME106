using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gam106School.Data.Configurations;

public sealed class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teacher");
        builder.HasKey(teacher => teacher.TeacherId);

        builder.Property(teacher => teacher.TeacherId).HasColumnName("TeacherId");
        builder.Property(teacher => teacher.Code).HasColumnName("MSGV").HasMaxLength(10).IsRequired();
        builder.Property(teacher => teacher.FullName).HasColumnName("FullName").HasMaxLength(100).IsRequired();
        builder.Property(teacher => teacher.Email).HasColumnName("Email").HasMaxLength(100).IsRequired();
        builder.Property(teacher => teacher.PasswordHash).HasColumnName("PasswordHash").HasMaxLength(255).IsRequired();

        builder.HasIndex(teacher => teacher.Code).IsUnique();
    }
}

using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gam106School.Data.Configurations;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student");
        builder.HasKey(student => student.StudentId);

        builder.Property(student => student.StudentId).HasColumnName("StudentId");
        builder.Property(student => student.Code).HasColumnName("MSSV").HasMaxLength(10).IsRequired();
        builder.Property(student => student.FullName).HasColumnName("FullName").HasMaxLength(100).IsRequired();
        builder.Property(student => student.DateOfBirth).HasColumnName("DateOfBirth").HasColumnType("date");
        builder.Property(student => student.Email).HasColumnName("Email").HasMaxLength(100).IsRequired();
        builder.Property(student => student.PasswordHash).HasColumnName("PasswordHash").HasMaxLength(255).IsRequired();
        builder.Property(student => student.ClassId).HasColumnName("ClassId");

        builder.HasIndex(student => student.Code).IsUnique();

        builder.HasOne(student => student.Class)
            .WithMany(schoolClass => schoolClass.Students)
            .HasForeignKey(student => student.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

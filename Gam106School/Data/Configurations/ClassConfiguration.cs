using Gam106School.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gam106School.Data.Configurations;

public sealed class ClassConfiguration : IEntityTypeConfiguration<Class>
{
    public void Configure(EntityTypeBuilder<Class> builder)
    {
        builder.ToTable("Class");
        builder.HasKey(schoolClass => schoolClass.ClassId);

        builder.Property(schoolClass => schoolClass.ClassId).HasColumnName("ClassId");
        builder.Property(schoolClass => schoolClass.ClassCode).HasColumnName("ClassCode").HasMaxLength(20).IsRequired();
        builder.Property(schoolClass => schoolClass.ClassName).HasColumnName("ClassName").HasMaxLength(100).IsRequired();
        builder.Property(schoolClass => schoolClass.TeacherId).HasColumnName("TeacherId");

        builder.HasIndex(schoolClass => schoolClass.ClassCode).IsUnique();

        builder.HasOne(schoolClass => schoolClass.Teacher)
            .WithMany(teacher => teacher.Classes)
            .HasForeignKey(schoolClass => schoolClass.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

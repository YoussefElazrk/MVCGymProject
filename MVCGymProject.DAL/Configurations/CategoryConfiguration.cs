using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCGymProject.DAL.Models;

namespace MVCGymProject.DAL.Configurations;

public class CategoryConfiguration : BaseEntityConfiguration<Category>
{
    public override void Configure(EntityTypeBuilder<Category> builder)
    {
        base.Configure(builder);

        builder.Property(c => c.CategoryName)
               .IsRequired()
               .HasMaxLength(20);

        builder.HasData(
    new Category { Id = 1, CategoryName = "Cardio", CreatedAt = new DateTime(2026, 1, 1) },
    new Category { Id = 2, CategoryName = "Strength Training", CreatedAt = new DateTime(2026, 1, 1) },
    new Category { Id = 3, CategoryName = "Yoga", CreatedAt = new DateTime(2026, 1, 1) },
    new Category { Id = 4, CategoryName = "Boxing", CreatedAt = new DateTime(2026, 1, 1) },
    new Category { Id = 5, CategoryName = "CrossFit", CreatedAt = new DateTime(2026, 1, 1) },
    new Category { Id = 6, CategoryName = "General Fitness", CreatedAt = new DateTime(2026, 1, 1) }
);
    }
}

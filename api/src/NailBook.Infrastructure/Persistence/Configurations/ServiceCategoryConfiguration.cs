using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NailBook.Domain.Entities;

namespace NailBook.Infrastructure.Persistence.Configurations;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> builder)
    {
        builder.ToTable("service_category");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .HasMaxLength(80)
            .IsRequired();

        // Sample categories so the walking skeleton has something to read.
        // The real catalog is managed from the admin panel (Phase 5).
        builder.HasData(
            new ServiceCategory { Id = new Guid("019a0000-0000-7000-8000-000000000001"), Name = "Acrílicas", SortOrder = 1, IsActive = true },
            new ServiceCategory { Id = new Guid("019a0000-0000-7000-8000-000000000002"), Name = "Gel", SortOrder = 2, IsActive = true },
            new ServiceCategory { Id = new Guid("019a0000-0000-7000-8000-000000000003"), Name = "Nail art", SortOrder = 3, IsActive = true },
            new ServiceCategory { Id = new Guid("019a0000-0000-7000-8000-000000000004"), Name = "Pedicure", SortOrder = 4, IsActive = true });
    }
}
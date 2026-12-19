using MarketPlace.Domain.Vendors.Entities;
using MarketPlace.Domain.Vendors.Enums;
using MarketPlace.Domain.Vendors.ValueObjects;
using MarketPlace.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketPlace.Infrastructure.Persistence.Configurations;

public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.HasKey(v => v.Id);
        builder
            .Property(v => v.Id)
            .HasConversion(id => id.Value, value => VendorId.Create(value))
            .ValueGeneratedNever();

        builder.Ignore(v => v.Products);

        builder.OwnsOne(v => v.ProfileUrl, nav =>
{
    nav.Property(p => p.Url).HasColumnName("ProfileUrl");
});


        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(v => v.LegalName).IsRequired().HasMaxLength(100);
        builder.Property(v => v.TradeName).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Description).HasMaxLength(1000);
   
        builder.Property(v => v.Status).HasConversion(
            status => status.ToString(),
            value => Enum.Parse<VendorStatus>(value)
        );
        builder.Property(v => v.BusinessAddress).IsRequired().HasMaxLength(250);
        builder.Property(v => v.ContactEmail).IsRequired().HasMaxLength(200);
        builder.Property(v => v.CreatedAt).IsRequired();
        builder.Property(v => v.UpdatedAt).IsRequired();

        builder.HasQueryFilter(v => !v.IsDeleted);
    }
}

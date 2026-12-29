using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Vendors.Entities;
using MarketPlace.Infrastructure.IntegrationTests.Fixtures;
using MarketPlace.Infrastructure.Persistence;
using MarketPlace.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.IntegrationTests.Products;

public class VendorRepositoryTests(PostgresFixture postgresFixture) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AddAsync_ShouldPersistVendorToDatabase()
    {
        var context = CreateDbContext(postgresFixture.ConnectionString);
        var repository = new VendorRepository(context);
        var vendorResult = CreateTestVendor();
        await repository.AddAsync(vendorResult.Value);
        await context.SaveChangesAsync();

        var savedVendor = context
            .Set<Vendor>()
            .FirstOrDefaultAsync(v => v.Id == vendorResult.Value.Id)
            .Result;
        Assert.NotNull(savedVendor);
        Assert.Equal(vendorResult.Value.LegalName, savedVendor!.LegalName);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnVendorFromDatabase()
    {
        var context = CreateDbContext(postgresFixture.ConnectionString);
        var repository = new VendorRepository(context);
        var vendorResult = CreateTestVendor();
        await repository.AddAsync(vendorResult.Value);
        await context.SaveChangesAsync();

        var getVendor = await repository.GetByIdAsync(vendorResult.Value.Id);
        Assert.NotNull(getVendor);
        Assert.Equal(vendorResult.Value.LegalName, getVendor!.LegalName);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateVendorInDatabase()
    {
        var context = CreateDbContext(postgresFixture.ConnectionString);
        var repository = new VendorRepository(context);
        var vendorResult = CreateTestVendor();
        await repository.AddAsync(vendorResult.Value);
        await context.SaveChangesAsync();

        var vendorToUpdate = await repository.GetByIdAsync(vendorResult.Value.Id);
        vendorToUpdate!.UpdateDetails(
            "Updated Legal Name",
            "Updated Trade Name",
            "Updated Description",
            "s@gmail.com"
        );
        await context.SaveChangesAsync();
        var updatedVendor = await repository.GetByIdAsync(vendorResult.Value.Id);
        Assert.NotNull(updatedVendor);
        Assert.Equal("Updated Legal Name", updatedVendor!.LegalName);
        Assert.Equal("Updated Trade Name", updatedVendor.TradeName);
        Assert.Equal("Updated Description", updatedVendor.Description);
        Assert.Equal("s@gmail.com", updatedVendor.ContactEmail);
    }

    private static Result<Vendor> CreateTestVendor()
    {
        var result = Vendor.Create(
            Guid.NewGuid(),
            "Test Legal Name",
            "Test Trade Name",
            "Test Description",
            "123 Test St, Test City, Test Country",
            "test@example.com"
        );
        return result;
    }

    private static ApplicationDbContext CreateDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        var context = new ApplicationDbContext(options);
        context.Database.MigrateAsync();
        return context;
    }
}

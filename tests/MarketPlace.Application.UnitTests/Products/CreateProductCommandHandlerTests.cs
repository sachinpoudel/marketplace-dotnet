using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Auth;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Products.Command.Create;
using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Vendors.Entities;
using MarketPlace.Domain.Vendors.Enums;
using MarketPlace.Domain.Vendors.ValueObjects;
using Microsoft.Extensions.Logging;
using Moq;

namespace MarketPlace.Application.UnitTests.Products;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock = new();
    private readonly Mock<IVendorRepository> _vendorRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    [Fact]
    public void Handle_WithUnauthenticatedUser_ShouldReturnFailureResult()
    {
        _currentUserMock.Setup(x => x.GetCurrentUserId()).Returns(Guid.Empty); // this will simulate an unauthenticated user by returning an empty GUID

        var command = CreateValidCommand();
        var handler = CreateHandler();
        var result = handler.Handle(command, CancellationToken.None).Result;
        Assert.True(result.IsFailure);

        _vendorRepositoryMock.Verify(
            x => x.GetVendorUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public void Handle_WithVendorNotFound_ShouldReturnFailureResult()
    {
        _currentUserMock.Setup(x => x.GetCurrentUserId()).Returns(Guid.NewGuid());

        _vendorRepositoryMock
            .Setup(x => x.GetVendorUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vendor)null); // Simulate vendor not

        var handler = CreateHandler();

        var command = CreateValidCommand();
        var result = handler.Handle(command, CancellationToken.None).Result;
        Assert.True(result.IsFailure);

        _categoryRepositoryMock.Verify(
            x =>
                x.CountValidLeafCategoriesAsync(
                    It.IsAny<List<CategoryId>>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_WithInvalidCategories_ShouldReturnFailureResult()
    {
        _currentUserMock.Setup(x => x.GetCurrentUserId()).Returns(Guid.NewGuid());
        _vendorRepositoryMock
            .Setup(x => x.GetVendorUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateActiveVendor(Guid.NewGuid()));
        _categoryRepositoryMock
            .Setup(x =>
                x.CountValidLeafCategoriesAsync(
                    It.IsAny<List<CategoryId>>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(0);
        var command = CreateValidCommand();
        var handler = CreateHandler();
        var result = await handler.Handle(command, CancellationToken.None);
        Assert.True(result.IsFailure);
    }

    private static CreateProductCommand CreateValidCommand()
    {
        return new CreateProductCommand(
            "Laptop",
            "Gaming laptop",
            1000m,
            10,
            "LAP-001",
            new List<string> { "https://example.com/image.jpg" },
            new List<string> { "Electronics" },
            new List<Guid> { Guid.NewGuid() }
        );
    }

    private CreateProductCommandHandler CreateHandler()
    {
        var logger = Mock.Of<ILogger<CreateProductCommandHandler>>();

        return new CreateProductCommandHandler(
            _productRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _vendorRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            logger
        );
    }

    private Vendor CreateActiveVendor(Guid userId)
    {
        var vendorResult = Vendor.Create(
            userId,
            "Legal Name",
            "Trade Name",
            "Description",
            "Business Address",
            "Email"
        );
        return vendorResult.IsSuccess ? vendorResult.Value : null;
    }
}

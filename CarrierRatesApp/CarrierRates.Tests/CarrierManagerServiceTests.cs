using CarrierRates.Core.Entities;
using CarrierRates.Infrastructure.Data;
using CarrierRates.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarrierRates.Tests;

public class CarrierManagerServiceTests
{
    private readonly AppDbContext _context;
    private readonly CarrierManagerService _service;
    private readonly Mock<ILogger<CarrierManagerService>> _loggerMock;

    public CarrierManagerServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        _loggerMock = new Mock<ILogger<CarrierManagerService>>();
        _service = new CarrierManagerService(_context, _loggerMock.Object);
    }

    [Fact]
    public async Task ToggleCarrierStatusAsync_ShouldReturnFailure_WhenDisablingLastActiveCarrier()
    {
        // Arrange
        _context.Carriers.Add(new CarrierConfig { Id = 1, Name = "Test", IsActive = true });
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ToggleCarrierStatusAsync(1, false, "Test", true);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Cannot disable the last active carrier.");
    }

    [Fact]
    public async Task ToggleCarrierStatusAsync_ShouldReturnFailure_WhenNotAdmin()
    {
        // Arrange
        _context.Carriers.Add(new CarrierConfig { Id = 1, Name = "Test", IsActive = true });
        _context.Carriers.Add(new CarrierConfig { Id = 2, Name = "Test2", IsActive = true });
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ToggleCarrierStatusAsync(1, false, "Test", false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Only administrators");
    }

    [Fact]
    public async Task ToggleCarrierStatusAsync_ShouldReturnFailure_WhenOngoingShipmentsExist()
    {
        // Arrange
        _context.Carriers.Add(new CarrierConfig { Id = 1, Name = "Test", IsActive = true, HasOngoingShipments = true });
        _context.Carriers.Add(new CarrierConfig { Id = 2, Name = "Test2", IsActive = true });
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ToggleCarrierStatusAsync(1, false, "Test", true);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Cannot disable a carrier with ongoing shipment processes.");
    }
}

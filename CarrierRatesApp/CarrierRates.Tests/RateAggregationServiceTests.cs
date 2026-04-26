using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;
using CarrierRates.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarrierRates.Tests;

public class RateAggregationServiceTests
{
    private readonly Mock<ICarrierService> _carrier1Mock;
    private readonly Mock<ICarrierService> _carrier2Mock;
    private readonly Mock<ICarrierManagerService> _managerMock;
    private readonly IMemoryCache _cache;
    private readonly RateAggregationService _service;

    public RateAggregationServiceTests()
    {
        _carrier1Mock = new Mock<ICarrierService>();
        _carrier1Mock.Setup(s => s.CarrierName).Returns("Carrier1");
        
        _carrier2Mock = new Mock<ICarrierService>();
        _carrier2Mock.Setup(s => s.CarrierName).Returns("Carrier2");

        _managerMock = new Mock<ICarrierManagerService>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        
        var loggerMock = new Mock<ILogger<RateAggregationService>>();
        
        _service = new RateAggregationService(
            new[] { _carrier1Mock.Object, _carrier2Mock.Object },
            _managerMock.Object,
            _cache,
            loggerMock.Object);
    }

    [Fact]
    public async Task GetAggregatedRatesAsync_ShouldOnlyCallActiveCarriers()
    {
        // Arrange
        var request = new ShippingRequestDto { 
            Origin = new AddressDto("123", "US"), 
            Destination = new AddressDto("456", "US"),
            Package = new PackageDto(5, new DimensionsDto(1,1,1))
        };
        
        _managerMock.Setup(m => m.GetCarriersAsync())
            .ReturnsAsync(new[] { new CarrierDto(1, "Carrier1", true, false, false) });

        _carrier1Mock.Setup(s => s.GetRatesAsync(request))
            .ReturnsAsync(new ShippingRateResponseDto { Carrier = "Carrier1" });

        // Act
        var result = await _service.GetAggregatedRatesAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value.First().Carrier.Should().Be("Carrier1");
        _carrier2Mock.Verify(s => s.GetRatesAsync(It.IsAny<ShippingRequestDto>()), Times.Never);
    }
}

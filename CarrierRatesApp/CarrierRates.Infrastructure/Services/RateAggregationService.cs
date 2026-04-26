using CarrierRates.Core.Common;
using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CarrierRates.Infrastructure.Services;

public class RateAggregationService : IRateAggregationService
{
    private readonly IEnumerable<ICarrierService> _carrierServices;
    private readonly ICarrierManagerService _carrierManager;
    private readonly IMemoryCache _cache;
    private readonly ILogger<RateAggregationService> _logger;

    public RateAggregationService(
        IEnumerable<ICarrierService> carrierServices,
        ICarrierManagerService carrierManager,
        IMemoryCache cache,
        ILogger<RateAggregationService> logger)
    {
        _carrierServices = carrierServices;
        _carrierManager = carrierManager;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ShippingRateResponseDto>>> GetAggregatedRatesAsync(ShippingRequestDto request)
    {
        string cacheKey = $"rates_{request.GetHashCode()}";
        if (_cache.TryGetValue(cacheKey, out IEnumerable<ShippingRateResponseDto>? cachedRates))
        {
            _logger.LogInformation("Returning cached rates for request.");
            return Result<IEnumerable<ShippingRateResponseDto>>.Success(cachedRates!);
        }

        var activeCarriers = (await _carrierManager.GetCarriersAsync())
            .Where(c => c.IsActive)
            .Select(c => c.Name)
            .ToList();

        if (!activeCarriers.Any())
        {
            return Result<IEnumerable<ShippingRateResponseDto>>.Failure("No active carriers available.");
        }

        var tasks = _carrierServices
            .Where(s => activeCarriers.Contains(s.CarrierName))
            .Select(async s => 
            {
                try 
                {
                    return await s.GetRatesAsync(request);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching rates from {CarrierName}", s.CarrierName);
                    return null!;
                }
            });

        var results = (await Task.WhenAll(tasks)).Where(r => r != null).ToList();

        if (!results.Any())
        {
             return Result<IEnumerable<ShippingRateResponseDto>>.Failure("Failed to retrieve rates from any carrier.");
        }

        _cache.Set(cacheKey, results, TimeSpan.FromMinutes(10));

        return Result<IEnumerable<ShippingRateResponseDto>>.Success(results);
    }
}

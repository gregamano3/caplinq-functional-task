using CarrierRates.Core.Common;
using CarrierRates.Core.Models;

namespace CarrierRates.Core.Interfaces;

/// <summary>
/// Service responsible for aggregating rates from all active carrier integrations.
/// </summary>
public interface IRateAggregationService
{
    /// <summary>
    /// Queries all active carriers in parallel and returns a combined list of rates.
    /// </summary>
    Task<Result<IEnumerable<ShippingRateResponseDto>>> GetAggregatedRatesAsync(ShippingRequestDto request);
}

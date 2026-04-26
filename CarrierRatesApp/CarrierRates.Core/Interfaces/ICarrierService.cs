using CarrierRates.Core.Models;

namespace CarrierRates.Core.Interfaces;

/// <summary>
/// Defines the contract for a carrier-specific rate fetching service.
/// </summary>
public interface ICarrierService
{
    /// <summary>
    /// The unique name of the carrier (e.g., "FedEx", "DHL").
    /// </summary>
    string CarrierName { get; }

    /// <summary>
    /// Fetches shipping rates based on the provided package and destination details.
    /// </summary>
    /// <param name="request">The unified shipping request parameters.</param>
    /// <returns>A standardized rate response containing available options.</returns>
    Task<ShippingRateResponseDto> GetRatesAsync(ShippingRequestDto request);
}

using System.Net.Http.Json;
using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;

namespace CarrierRates.Infrastructure.Adapters;

/// <summary>
/// Adapter for the DHL Shipping API. 
/// Handles translation between the internal unified request/response and DHL-specific formats.
/// </summary>
public class DhlCarrierService : ICarrierService
{
    private readonly HttpClient _httpClient;
    public string CarrierName => "DHL";

    public DhlCarrierService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches shipping rates from DHL and maps them to the unified DTO.
    /// </summary>
    public async Task<ShippingRateResponseDto> GetRatesAsync(ShippingRequestDto request)
    {
        // Map internal request to DHL-specific JSON structure
        var dhlRequest = new
        {
            from = new { zipCode = request.Origin.PostalCode, country = request.Origin.CountryCode },
            to = new { zipCode = request.Destination.PostalCode, country = request.Destination.CountryCode },
            parcel = new
            {
                weightKg = request.Package.Weight,
                sizeCm = new { length = request.Package.Dimensions.Length, width = request.Package.Dimensions.Width, height = request.Package.Dimensions.Height }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.dhl.com/rates", dhlRequest);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<DhlResponse>();
        
        // Map DHL-specific response back to unified ShippingRateResponseDto
        return new ShippingRateResponseDto
        {
            Carrier = "DHL",
            RateOptions = content?.options.Select(o => new RateOption
            {
                ServiceName = o.name,
                EstimatedDelivery = DateTime.Parse(o.deliveryDate),
                Price = new MoneyDto(o.price, "USD")
            }) ?? Enumerable.Empty<RateOption>()
        };
    }

    private record DhlResponse(string provider, List<DhlOption> options);
    private record DhlOption(string name, string deliveryDate, decimal price);
}

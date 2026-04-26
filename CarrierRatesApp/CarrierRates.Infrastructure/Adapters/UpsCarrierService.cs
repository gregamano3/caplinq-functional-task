using System.Net.Http.Json;
using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;

namespace CarrierRates.Infrastructure.Adapters;

/// <summary>
/// Adapter for the UPS Shipping API.
/// Encapsulates the logic for communicating with UPS and normalizing the data.
/// </summary>
public class UpsCarrierService : ICarrierService
{
    private readonly HttpClient _httpClient;
    public string CarrierName => "UPS";

    public UpsCarrierService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches shipping rates from UPS and translates them into a standardized format.
    /// </summary>
    public async Task<ShippingRateResponseDto> GetRatesAsync(ShippingRequestDto request)
    {
        // Build the nested structure required by the UPS API
        var upsRequest = new
        {
            shipment = new
            {
                originPostalCode = request.Origin.PostalCode,
                destinationPostalCode = request.Destination.PostalCode,
                originCountryCode = request.Origin.CountryCode,
                destinationCountryCode = request.Destination.CountryCode,
                weightLbs = request.Package.Weight,
                dimensionsInches = new { length = request.Package.Dimensions.Length, width = request.Package.Dimensions.Width, height = request.Package.Dimensions.Height }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.ups.com/rates", upsRequest);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<UpsResponse>();
        
        // Return a standardized response irrespective of UPS's internal naming conventions
        return new ShippingRateResponseDto
        {
            Carrier = "UPS",
            RateOptions = content?.services.Select(o => new RateOption
            {
                ServiceName = o.service,
                EstimatedDelivery = DateTime.Parse(o.eta),
                Price = new MoneyDto(o.cost, "USD")
            }) ?? Enumerable.Empty<RateOption>()
        };
    }

    private record UpsResponse(string company, List<UpsOption> services);
    private record UpsOption(string service, string eta, decimal cost);
}

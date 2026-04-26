using System.Net.Http.Json;
using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;

namespace CarrierRates.Infrastructure.Adapters;

/// <summary>
/// Adapter for the FedEx Shipping API.
/// Maps internal requests to FedEx-specific payload and back.
/// </summary>
public class FedExCarrierService : ICarrierService
{
    private readonly HttpClient _httpClient;
    public string CarrierName => "FedEx";

    public FedExCarrierService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches shipping rates from FedEx and standardizes the result.
    /// </summary>
    public async Task<ShippingRateResponseDto> GetRatesAsync(ShippingRequestDto request)
    {
        // Construct FedEx-specific request payload
        var fedexRequest = new
        {
            origin = new { postalCode = request.Origin.PostalCode, countryCode = request.Origin.CountryCode },
            destination = new { postalCode = request.Destination.PostalCode, countryCode = request.Destination.CountryCode },
            @package = new
            {
                weight = request.Package.Weight,
                dimensions = new { length = request.Package.Dimensions.Length, width = request.Package.Dimensions.Width, height = request.Package.Dimensions.Height }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.fedex.com/rates", fedexRequest);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<FedExResponse>();
        
        // Map the proprietary FedEx response structure to our unified record
        return new ShippingRateResponseDto
        {
            Carrier = "FedEx",
            RateOptions = content?.serviceOptions.Select(o => new RateOption
            {
                ServiceName = o.serviceName,
                EstimatedDelivery = DateTime.Parse(o.estimatedDelivery),
                Price = new MoneyDto(o.rate, "USD")
            }) ?? Enumerable.Empty<RateOption>()
        };
    }

    private record FedExResponse(string carrier, List<FedExOption> serviceOptions);
    private record FedExOption(string serviceName, string estimatedDelivery, decimal rate);
}

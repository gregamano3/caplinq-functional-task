namespace CarrierRates.Core.Models;

public record ShippingRateResponseDto
{
    public string Carrier { get; init; } = string.Empty;
    public IEnumerable<RateOption> RateOptions { get; init; } = Enumerable.Empty<RateOption>();
}

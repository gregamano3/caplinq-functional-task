namespace CarrierRates.Core.Models;

public record RateOption
{
    public string ServiceName { get; init; } = string.Empty;
    public DateTime EstimatedDelivery { get; init; }
    public MoneyDto Price { get; init; } = null!;
}

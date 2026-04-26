namespace CarrierRates.Core.Models;

public record ShippingRequestDto
{
    public AddressDto Origin { get; init; } = null!;
    public AddressDto Destination { get; init; } = null!;
    public PackageDto Package { get; init; } = null!;
}

public record AddressDto(string PostalCode, string CountryCode);

public record PackageDto(double Weight, DimensionsDto Dimensions);

public record DimensionsDto(double Length, double Width, double Height);

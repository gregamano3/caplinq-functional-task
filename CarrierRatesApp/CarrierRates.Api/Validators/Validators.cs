using CarrierRates.Core.Models;
using FluentValidation;

namespace CarrierRates.Api.Validators;

public class UpsertCarrierValidator : AbstractValidator<UpsertCarrierDto>
{
    public UpsertCarrierValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ApiUrl).NotEmpty().Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _)).WithMessage("Invalid API URL format.");
        RuleFor(x => x.ApiKey).NotEmpty().MinimumLength(10);
    }
}

public class ShippingRequestValidator : AbstractValidator<ShippingRequestDto>
{
    public ShippingRequestValidator()
    {
        RuleFor(x => x.Origin.CountryCode).NotEmpty().Length(2);
        RuleFor(x => x.Destination.CountryCode).NotEmpty().Length(2);
        RuleFor(x => x.Package.Weight).GreaterThan(0);
    }
}

public class ToggleStatusRequestValidator : AbstractValidator<ToggleStatusRequestDto>
{
    public ToggleStatusRequestValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().When(x => !x.IsActive).WithMessage("Reason is required when disabling a carrier.");
    }
}

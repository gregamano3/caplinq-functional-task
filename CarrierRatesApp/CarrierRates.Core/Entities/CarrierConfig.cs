namespace CarrierRates.Core.Entities;

public class CarrierConfig
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    
    // Additional fields for business rules
    public bool HasOngoingShipments { get; set; }
    public bool HasPendingInvoices { get; set; }

    public (bool CanDisable, string ErrorMessage) ValidateCanDisable()
    {
        if (HasOngoingShipments)
            return (false, "Cannot disable a carrier with ongoing shipment processes.");

        if (HasPendingInvoices)
            return (false, "Cannot disable a carrier with pending invoices or settlements.");

        return (true, string.Empty);
    }
}

namespace CarrierRates.Core.Models;

public record CarrierDto(
    int Id,
    string Name,
    bool IsActive,
    bool HasOngoingShipments,
    bool HasPendingInvoices
);

public record UpsertCarrierDto(
    string Name,
    string ApiUrl,
    string ApiKey,
    bool IsActive
);

public record ToggleStatusRequestDto(
    bool IsActive, 
    string Reason
);

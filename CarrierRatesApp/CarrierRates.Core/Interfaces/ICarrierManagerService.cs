using CarrierRates.Core.Common;
using CarrierRates.Core.Models;

namespace CarrierRates.Core.Interfaces;

/// <summary>
/// Handles the management of carrier configurations and business rules for status changes.
/// </summary>
public interface ICarrierManagerService
{
    Task<IEnumerable<CarrierDto>> GetCarriersAsync();
    Task<Result<CarrierDto>> GetCarrierByIdAsync(int id);
    Task<Result<int>> AddCarrierAsync(UpsertCarrierDto carrier);
    Task<Result> UpdateCarrierAsync(int id, UpsertCarrierDto carrier);
    Task<Result> RemoveCarrierAsync(int id);

    /// <summary>
    /// Toggles the active status of a carrier while enforcing business rules.
    /// </summary>
    Task<Result> ToggleCarrierStatusAsync(int id, bool isActive, string reason, bool isAdmin);
}

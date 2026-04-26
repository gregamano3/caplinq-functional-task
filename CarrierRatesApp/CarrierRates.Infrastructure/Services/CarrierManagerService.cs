using CarrierRates.Core.Common;
using CarrierRates.Core.Entities;
using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;
using CarrierRates.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CarrierRates.Infrastructure.Services;

public class CarrierManagerService : ICarrierManagerService
{
    private readonly AppDbContext _context;
    private readonly ILogger<CarrierManagerService> _logger;

    public CarrierManagerService(AppDbContext context, ILogger<CarrierManagerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<CarrierDto>> GetCarriersAsync()
    {
        return await _context.Carriers
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<Result<CarrierDto>> GetCarrierByIdAsync(int id)
    {
        var carrier = await _context.Carriers.FindAsync(id);
        if (carrier == null) return Result<CarrierDto>.Failure("Carrier not found");
        return Result<CarrierDto>.Success(MapToDto(carrier));
    }

    public async Task<Result<int>> AddCarrierAsync(UpsertCarrierDto dto)
    {
        var carrier = new CarrierConfig
        {
            Name = dto.Name,
            ApiUrl = dto.ApiUrl,
            ApiKey = dto.ApiKey,
            IsActive = dto.IsActive
        };

        _context.Carriers.Add(carrier);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Added new carrier {CarrierName} with ID {Id}", carrier.Name, carrier.Id);
        return Result<int>.Success(carrier.Id);
    }

    public async Task<Result> UpdateCarrierAsync(int id, UpsertCarrierDto dto)
    {
        var carrier = await _context.Carriers.FindAsync(id);
        if (carrier == null) return Result.Failure("Carrier not found");

        carrier.Name = dto.Name;
        carrier.ApiUrl = dto.ApiUrl;
        carrier.ApiKey = dto.ApiKey;
        carrier.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated carrier {Id}", id);
        return Result.Success();
    }

    public async Task<Result> RemoveCarrierAsync(int id)
    {
        var carrier = await _context.Carriers.FindAsync(id);
        if (carrier == null) return Result.Failure("Carrier not found");

        _context.Carriers.Remove(carrier);
        await _context.SaveChangesAsync();
        
        _logger.LogWarning("Removed carrier {Id}", id);
        return Result.Success();
    }

    public async Task<Result> ToggleCarrierStatusAsync(int id, bool isActive, string reason, bool isAdmin)
    {
        var carrier = await _context.Carriers.FindAsync(id);
        if (carrier == null) return Result.Failure("Carrier not found");

        if (!isActive)
        {
            if (!isAdmin) return Result.Failure("Only administrators can disable carriers.");

            var (canDisable, error) = carrier.ValidateCanDisable();
            if (!canDisable) return Result.Failure(error);

            var activeCount = await _context.Carriers.CountAsync(c => c.IsActive);
            if (activeCount <= 1 && carrier.IsActive)
            {
                return Result.Failure("Cannot disable the last active carrier.");
            }

            _logger.LogInformation("Carrier {CarrierName} (ID: {Id}) disabled. Reason: {Reason}", carrier.Name, id, reason);
        }
        else
        {
            _logger.LogInformation("Carrier {CarrierName} (ID: {Id}) enabled.", carrier.Name, id);
        }

        carrier.IsActive = isActive;
        await _context.SaveChangesAsync();
        return Result.Success();
    }

    private static CarrierDto MapToDto(CarrierConfig carrier) => new(
        carrier.Id,
        carrier.Name,
        carrier.IsActive,
        carrier.HasOngoingShipments,
        carrier.HasPendingInvoices
    );
}

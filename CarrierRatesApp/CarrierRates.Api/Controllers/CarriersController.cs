using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarrierRates.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CarriersController : ControllerBase
{
    private readonly ICarrierManagerService _carrierManager;

    public CarriersController(ICarrierManagerService carrierManager)
    {
        _carrierManager = carrierManager;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CarrierDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CarrierDto>>> GetCarriers()
    {
        return Ok(await _carrierManager.GetCarriersAsync());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CarrierDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarrierDto>> GetCarrier(int id)
    {
        var result = await _carrierManager.GetCarrierByIdAsync(id);
        if (result.IsFailure) return NotFound(result.Error);
        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddCarrier([FromBody] UpsertCarrierDto carrier)
    {
        var result = await _carrierManager.AddCarrierAsync(carrier);
        if (result.IsFailure) return BadRequest(result.Error);
        
        return CreatedAtAction(nameof(GetCarrier), new { id = result.Value }, result.Value);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateCarrier(int id, [FromBody] UpsertCarrierDto carrier)
    {
        var result = await _carrierManager.UpdateCarrierAsync(id, carrier);
        if (result.IsFailure) return NotFound(result.Error);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteCarrier(int id)
    {
        var result = await _carrierManager.RemoveCarrierAsync(id);
        if (result.IsFailure) return NotFound(result.Error);
        return NoContent();
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> ToggleStatus(int id, [FromBody] ToggleStatusRequestDto request, [FromHeader(Name = "X-Role")] string role = "User")
    {
        bool isAdmin = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        var result = await _carrierManager.ToggleCarrierStatusAsync(id, request.IsActive, request.Reason, isAdmin);
        
        if (result.IsFailure)
        {
            if (result.Error.Contains("Only administrators")) return Forbid();
            if (result.Error.Contains("not found")) return NotFound(result.Error);
            return BadRequest(result.Error);
        }

        return NoContent();
    }
}

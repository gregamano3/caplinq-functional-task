using CarrierRates.Core.Interfaces;
using CarrierRates.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarrierRates.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RatesController : ControllerBase
{
    private readonly IRateAggregationService _aggregationService;

    public RatesController(IRateAggregationService aggregationService)
    {
        _aggregationService = aggregationService;
    }

    [HttpPost("query")]
    [ProducesResponseType(typeof(IEnumerable<ShippingRateResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ShippingRateResponseDto>>> QueryRates([FromBody] ShippingRequestDto request)
    {
        var result = await _aggregationService.GetAggregatedRatesAsync(request);
        if (result.IsFailure) return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
}

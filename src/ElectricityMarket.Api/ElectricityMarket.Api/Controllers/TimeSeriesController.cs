using ElectricityMarket.Application.UseCases;
using ElectricityMarket.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ElectricityMarket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TimeSeriesController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TimeSeriesDto>> Create([FromServices] ICreateTimeSeries useCase, [FromBody] CreateTimeSeriesDto request, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(request, cancellationToken);
        if (result.Errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(result.Errors.ToDictionary(entry => entry.Key, entry => entry.Value)));
        }

        var created = result.TimeSeries!;
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TimeSeriesDto>> Update(Guid id, [FromServices] IUpdateTimeSeries useCase, [FromBody] UpdateTimeSeriesDto request, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(id, request, cancellationToken);
        if (result.Errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(result.Errors.ToDictionary(entry => entry.Key, entry => entry.Value)));
        }
        return result.TimeSeries is null ? NotFound() : Ok(result.TimeSeries);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, [FromServices] IDeleteTimeSeries useCase, CancellationToken cancellationToken)
    {
        return await useCase.ExecuteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TimeSeriesListDto>>> GetAll([FromServices] IGetTimeSeries useCase, [FromQuery] Guid? biddingZoneId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(biddingZoneId, from, to, cancellationToken);
        if (result.Errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(result.Errors.ToDictionary(entry => entry.Key, entry => entry.Value)));
        }
        return Ok(result.TimeSeries);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TimeSeriesDto>> GetById(Guid id, [FromServices] IGetTimeSeriesById useCase, CancellationToken cancellationToken)
    {
        var timeSeries = await useCase.ExecuteAsync(id, cancellationToken);
        return timeSeries is null ? NotFound() : Ok(timeSeries);
    }
}

using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.FinancialManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class IncomeController : ControllerBase
{
    private readonly IIncomeService _incomeService;

    public IncomeController(IIncomeService incomeService)
    {
        _incomeService = incomeService;
    }

    [HttpGet]
    [EndpointSummary("List incomes")]
    [ProducesResponseType<PagedResponse<IncomeResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] IncomeFilter filter, CancellationToken cancellationToken)
    {
        var response = await _incomeService.ListAsync(filter, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an income by id")]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _incomeService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [EndpointSummary("Create an income")]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] SaveIncomeRequest request, CancellationToken cancellationToken)
    {
        var response = await _incomeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.IncomeId }, response);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an income")]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] SaveIncomeRequest request, CancellationToken cancellationToken)
    {
        var response = await _incomeService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an income")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _incomeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

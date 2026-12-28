using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.FinancialManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpGet]
    [EndpointSummary("List expenses")]
    [ProducesResponseType<PagedResponse<ExpenseResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] ExpenseFilter filter, CancellationToken cancellationToken)
    {
        var response = await _expenseService.ListAsync(filter, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an expense by id")]
    [ProducesResponseType<ExpenseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _expenseService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}/convert")]
    [EndpointSummary("Convert an expense to another currency")]
    [ProducesResponseType<ConvertedExpenseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Convert(Guid id, [FromQuery] string currency, CancellationToken cancellationToken)
    {
        var response = await _expenseService.ConvertAsync(id, currency, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [EndpointSummary("Create an expense")]
    [ProducesResponseType<ExpenseResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] SaveExpenseRequest request, CancellationToken cancellationToken)
    {
        var response = await _expenseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.ExpenseId }, response);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an expense")]
    [ProducesResponseType<ExpenseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] SaveExpenseRequest request, CancellationToken cancellationToken)
    {
        var response = await _expenseService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an expense")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _expenseService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

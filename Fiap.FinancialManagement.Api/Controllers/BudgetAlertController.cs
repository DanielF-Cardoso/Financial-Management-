using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiap.FinancialManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class BudgetAlertController : ControllerBase
{
    private readonly IBudgetAlertService _budgetAlertService;

    public BudgetAlertController(IBudgetAlertService budgetAlertService)
    {
        _budgetAlertService = budgetAlertService;
    }

    [HttpGet]
    [EndpointSummary("List budget alerts")]
    [ProducesResponseType<IReadOnlyCollection<BudgetAlertResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var response = await _budgetAlertService.ListAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a budget alert by id")]
    [ProducesResponseType<BudgetAlertResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _budgetAlertService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }
}

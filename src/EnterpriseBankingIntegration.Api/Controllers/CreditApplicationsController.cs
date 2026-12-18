using EnterpriseBankingIntegration.Application.CreditApplications.Commands;
using EnterpriseBankingIntegration.Application.CreditApplications.Queries;
using EnterpriseBankingIntegration.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseBankingIntegration.Api.Controllers;

[ApiController]
[Route("api/credit-applications")]
public sealed class CreditApplicationsController : ControllerBase
{
    private readonly CreateCreditApplicationCommandHandler _createHandler;

    private readonly SubmitCreditApplicationCommandHandler _submitHandler;

    private readonly GetCreditApplicationByIdQueryHandler _getHandler;

    public CreditApplicationsController(
        CreateCreditApplicationCommandHandler createHandler,
        SubmitCreditApplicationCommandHandler submitHandler,
        GetCreditApplicationByIdQueryHandler getHandler)
    {
        _createHandler = createHandler;
        _submitHandler = submitHandler;
        _getHandler = getHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCreditApplicationCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await _createHandler.HandleAsync(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                new { id });
        }
        catch (DomainException exception)
        {
            return Problem(
                title: "Credit application validation failed.",
                detail: exception.Message,
                statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _getHandler.HandleAsync(
            new GetCreditApplicationByIdQuery(id),
            cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var submitted = await _submitHandler.HandleAsync(
                new SubmitCreditApplicationCommand(id),
                cancellationToken);

            if (!submitted)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (DomainException exception)
        {
            return Problem(
                title: "Credit application submission failed.",
                detail: exception.Message,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}

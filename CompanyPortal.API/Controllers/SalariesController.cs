using CompanyPortal.Application.Common.Response;
using CompanyPortal.Application.Features.Salaries.Commands;
using CompanyPortal.Application.Features.Salaries.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SalariesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetAll(
        [FromQuery] GetAllSalariesQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IResult> GetByEmployeeId(
        string employeeId,
        CancellationToken cancellationToken)
    {
        var query = new GetSalaryByEmployeeIdQuery(employeeId);
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpPost]
    public async Task<IResult> Create(
        [FromBody] CreateSalaryCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpPut("employee/{employeeId}")]
    public async Task<IResult> Update(
        string employeeId,
        [FromBody] UpdateSalaryCommand command,
        CancellationToken cancellationToken)
    {
        if (employeeId != command.EmployeeId)
        {
            return ApiResponseResults.BadRequest("Employee ID mismatch");
        }

        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpDelete("employee/{employeeId}")]
    public async Task<IResult> Delete(
        string employeeId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteSalaryCommand(employeeId);
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }
}

using CompanyPortal.Application.Common.Response;
using CompanyPortal.Application.Features.Employees.Commands;
using CompanyPortal.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetAll(
        [FromQuery] GetAllEmployeesQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpGet("{id}")]
    public async Task<IResult> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var query = new GetEmployeeByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> Create(
        [FromBody] CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> Update(
        string id,
        [FromBody] UpdateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return ApiResponseResults.BadRequest("ID mismatch");
        }

        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteEmployeeCommand(id);
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }
}

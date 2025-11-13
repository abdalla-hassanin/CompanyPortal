using CompanyPortal.Application.Common.Response;
using CompanyPortal.Application.Features.Departments.Commands;
using CompanyPortal.Application.Features.Departments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetAll(
        [FromQuery] GetAllDepartmentsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpGet("dropdown")]
    public async Task<IResult> GetDropdown(CancellationToken cancellationToken)
    {
        var query = new GetDepartmentsDropdownQuery();
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpGet("{id}")]
    public async Task<IResult> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var query = new GetDepartmentByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> Create(
        [FromBody] CreateDepartmentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> Update(
        string id,
        [FromBody] UpdateDepartmentCommand command,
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
        var command = new DeleteDepartmentCommand(id);
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }
}
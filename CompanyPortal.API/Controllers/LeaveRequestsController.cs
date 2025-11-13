using CompanyPortal.Application.Common.Response;
using CompanyPortal.Application.Features.LeaveRequests.Commands;
using CompanyPortal.Application.Features.LeaveRequests.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveRequestsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetAll(
        [FromQuery] GetAllLeaveRequestsQuery query,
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
        var query = new GetLeaveRequestByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpGet("employee/{employeeId}/pending-count")]
    public async Task<IResult> GetPendingCount(
        string employeeId,
        CancellationToken cancellationToken)
    {
        var query = new GetEmployeePendingLeaveRequestsCountQuery(employeeId);
        var result = await mediator.Send(query, cancellationToken);
        return result.ToResult();
    }

    [HttpPost]
    public async Task<IResult> Create(
        [FromBody] CreateLeaveRequestCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IResult> UpdateStatus(
        string id,
        [FromBody] UpdateLeaveRequestStatusCommand command,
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
    public async Task<IResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteLeaveRequestCommand(id);
        var result = await mediator.Send(command, cancellationToken);
        return result.ToResult();
    }
}
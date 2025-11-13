namespace CompanyPortal.Application.Features.LeaveRequests;

public record LeaveRequestDto(
    string Id,
    string EmployeeId,
    string EmployeeName,
    string EmployeeEmail,
    string DepartmentName,
    DateTime StartDate,
    DateTime EndDate,
    int TotalDays,
    string Status,
    DateTime CreatedAt,
    string? Reason
);

public record LeaveRequestListDto(
    string Id,
    string EmployeeName,
    DateTime StartDate,
    DateTime EndDate,
    int TotalDays,
    string Status,
    DateTime CreatedAt
);

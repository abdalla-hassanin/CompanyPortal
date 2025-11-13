namespace CompanyPortal.Application.Features.Salaries;

public record SalaryDto(
    string Id,
    string EmployeeId,
    string EmployeeName,
    string EmployeeEmail,
    string DepartmentName,
    decimal Amount,
    DateTime LastUpdated
);
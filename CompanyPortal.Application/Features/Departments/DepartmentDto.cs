namespace CompanyPortal.Application.Features.Departments;

public record DepartmentDto(
    string Id,
    string Name,
    int EmployeeCount
);

public record DepartmentListDto(
    string Id,
    string Name
);
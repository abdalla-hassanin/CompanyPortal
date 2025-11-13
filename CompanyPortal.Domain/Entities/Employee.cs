namespace CompanyPortal.Domain.Entities;

public class Employee
{
    public string Id { get; set; }=Ulid.NewUlid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ManagerId { get; set; }
    public string DepartmentId { get; set; }=string.Empty;
    
    // Navigation Properties
    public Employee? Manager { get; set; }
    public Department Department { get; set; } = null!;
    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public Salary? Salary { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
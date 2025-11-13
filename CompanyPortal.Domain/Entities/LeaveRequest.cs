namespace CompanyPortal.Domain.Entities;

public class LeaveRequest
{
    public string Id { get; set; }=Ulid.NewUlid().ToString();
    public string EmployeeId { get; set; }=string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
    
    // Navigation Property
    public Employee Employee { get; set; } = null!;
}
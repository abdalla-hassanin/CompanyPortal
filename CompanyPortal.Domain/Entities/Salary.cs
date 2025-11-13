namespace CompanyPortal.Domain.Entities;

public class Salary
{
    public string Id { get; set; }=Ulid.NewUlid().ToString();
    public string EmployeeId { get; set; }=string.Empty;
    public decimal Amount { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    
    // Navigation Property
    public Employee Employee { get; set; } = null!;
}
namespace InsuCore.Domain.Entities
{
    public class Employee
    {

        public int Id { get; set; }
        public string? ExternalId { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int BranchId { get; set; }
        public int? ReportingManagerId { get; set; }
        public Employee? ReportingManager { get; set; }

        public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
        public Branch Branch { get; set; }
        public ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
        
        public string? Status { get; set; }
        public byte[]? Signature { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }

    public struct EmployeeStatus {
        public static string ONLINE = "ONLINE";
        public static string OFFLINE = "OFFLINE";
    }
}

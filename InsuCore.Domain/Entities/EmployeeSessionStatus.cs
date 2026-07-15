namespace InsuCore.Domain.Entities
{
    public class EmployeeSessionStatus
    {
        public int Id { get; set; }
        public bool IsAuth { get; set; }
        public int  EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime  CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

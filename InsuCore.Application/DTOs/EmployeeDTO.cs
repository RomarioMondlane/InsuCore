namespace InsuCore.Application.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? ExternalId { get; set; }
        public ICollection<EmployeeRoleDTO> EmployeeRoles { get; set; } = new List<EmployeeRoleDTO>();
        public string Status { get; set; }
       
        public DateTime? UpdatedAt { get; set; }
    }
}

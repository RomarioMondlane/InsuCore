namespace InsuCore.Shared.Models
{
    public class SecureBridgeEmployee
    {
        public int? employeeId { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string? Email { get; set; }
        public string? UserCode { get; set; }
        public byte[]? Picture { get; set; }
        public byte[]? Signature { get; set; }
    }
}

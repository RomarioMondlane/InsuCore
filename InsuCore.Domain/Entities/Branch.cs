namespace InsuCore.Domain.Entities
{
    public class Branch
    {

        public int Id { get; set; }
        public string  Name { get; set; }
        public string Description { get; set; }
        public int PartenerId { get; set; }
        public Partner Partener { get; set; }
        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }


        public string Location { get; set; }
        public string Email { get; set; }
        public virtual List<Employee> Employees { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

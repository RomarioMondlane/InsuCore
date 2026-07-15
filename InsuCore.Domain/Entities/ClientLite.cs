namespace InsuCore.Domain.Entities
{
    public class ClientLite
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public string DocumentNumber { get; set; }
        public string Profission { get; set; }
        public string NUIT { get; set; }
        public string Workplace { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

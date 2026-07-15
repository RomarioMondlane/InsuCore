namespace InsuCore.Domain.Entities
{
    public class Partner
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string PolicyNumber { get; set; }
        public string InitialCertificateNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual List<Branch> Branches { get; set; }
        public virtual List<Stamp> Stamps { get; set; }
    }
}

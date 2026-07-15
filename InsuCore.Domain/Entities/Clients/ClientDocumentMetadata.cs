namespace InsuCore.Domain.Entities.Clients
{
    public class ClientDocumentMetadata
    {
        public int Id { get; set; }
        public byte[] Data { get; set; }
        public string? ExternalId { get; set; }
        public int DocumentTypeId { get; set; }
        public DocumentType DocumentType { get; set; }
        public Guid? Key { get; set; } = Guid.NewGuid();
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}

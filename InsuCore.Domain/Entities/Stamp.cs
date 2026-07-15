namespace InsuCore.Domain.Entities
{
    public class Stamp
    {
        public int Id { get; set; }
        public byte[] Data { get; set; }
        public int PartnerId { get; set; }
        public Partner Partner { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}

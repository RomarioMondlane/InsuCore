using InsuCore.Domain.Entities;

namespace InsuCore.Application.DTOs
{
    public class DigitalSignatureDTO
    {
        public int Id { get; set; }
        public byte[] Data { get; set; }
        public int SignatureTypeId { get; set; }
    }
}

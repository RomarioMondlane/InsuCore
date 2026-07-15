using System.ComponentModel.DataAnnotations;

namespace InsuCore.Domain.Entities.Clients
{
    public class ClientIdentityDocument
    {

        public int Id { get; set; }

        [StringLength(50)]
        public string Number { get; set; }
        public string PlaceOfIssue { get; set; } 
        public DateTime IssueDate { get; set; } 
        public DateTime? ExpiryDate { get; set; }
        public DateTime BirthDate { get; set; }
        public string PlaceOfBirth { get; set; }
        public GenderType Gender { get; set; } = GenderType.RatherNotSay;
        public int MaritalStatusId { get; set; }
        public int ClientId { get; set; }
        public bool HasExpiryDate { get; set; }
        public int DocumentTypeId { get; set; }
        public DocumentType DocumentType { get; set; }
       
        public Client Client { get; set; }
        public MaritalStatus MaritalStatus { get; set; }


        public enum GenderType
        {
            Male,
            Female,
            RatherNotSay
        }
    }
}

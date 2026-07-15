using static InsuCore.Domain.Entities.Clients.ClientIdentityDocument;

namespace InsuCore.Application.DTOs
{
    public class ClientIdentityDocumentDto
    {
        public int Id { get; set; }

        public string Number { get; set; }

        public string PlaceOfIssue { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime BirthDate { get; set; }

        public string PlaceOfBirth { get; set; }

        public GenderType Gender { get; set; } = GenderType.RatherNotSay;

        public int MaritalStatusId { get; set; }

        public int ClientId { get; set; }

        public int DocumentTypeId { get; set; }

        public bool HasExpiryDate { get; set; }
    }
    //public class ClientIdentityDocumentDto
    //{
    //    public int Id { get; set; }
    //    public string Number { get; set; }
    //    public string PlaceOfIssue { get; set; }
    //    public DateTime IssueDate { get; set; }
    //    public DateTime ExpiryDate { get; set; }
    //    public DateTime BirthDate { get; set; }
    //    public string PlaceOfBirth { get; set; }
    //    public GenderType Gender { get; set; } = GenderType.RatherNotSay;
    //    public int MaritalStatusId { get; set; } 
    //    public int DocumentTypeId { get; set; }
    //    public bool HasExpiryDate { get; set; }
    //}

}

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuCore.Domain.Entities.Clients
{
    [Index(nameof(ClientCode), IsUnique = true)]
    public class Client
    {
        public int Id { get; set; }
        public string ClientCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [StringLength(9)]
        public string NUIT { get; set; }
        public string? NUEL { get; set; }

        public string? Email { get; set; }

        public int OccupationId { get; set; }
        public Occupation Occupation { get; set; }
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; }

        public int NationalityId { get; set; }
        public Nationality Nationality { get; set; }

        public int DegreeTitleId { get; set; }
        public DegreeTitle DegreeTitle { get; set; }
        public int BirthDistrictId { get; set; }
        public District BirthDistrict { get; set; }
        public int? ClientSegmentId { get; set; }
        public ClientSegment ClientSegment { get; set; }
        public ClientStatus  Status { get; set; }= ClientStatus.Draft;
        public int CreatorId { get; set; }
        public Employee Creator { get; set; }
        public int? ModifiedById { get; set; }
        
        public int ClientAddressId { get; set; }
        public ClientIdentityDocument ClientIdentityDocument { get; set; }
        public ClientAddress ClientAddress { get; set; }
        public Employee? ModifiedBy { get; set; }
        public ICollection<PhoneNumber> PhoneNumbers { get; set; }=new List<PhoneNumber>();

        public ICollection<ClientDocumentMetadata> ClientDocuments { get; set; } = new List<ClientDocumentMetadata>();
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public enum ClientStatus
        {
            Draft,               
            PendingReview,      
            Active,              
            Rejected,           
            Suspended,          
            Inactive,           
            Closed              
        }
        public static string GenerateClientCode()
        {
            string prefix = "CL";   
            string timestamp = DateTime.Now.ToString("yyMMddHHmmssfff");
            return $"{prefix}{timestamp}";
        }
    }


}

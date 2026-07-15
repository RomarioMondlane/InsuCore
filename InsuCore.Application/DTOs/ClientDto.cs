using InsuCore.Domain.Entities;
using InsuCore.Domain.Entities.Clients;

namespace InsuCore.Application.DTOs
{
    public class ClientDto
    {
        public int Id { get; set; }
        public string? ClientCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }  
        public int CreatorBranchId { get; set; } 
        public string NUIT { get; set; }
        public string? NUEL { get; set; }
        public int OccupationId { get; set; }
        public  Occupation? Occupation  { get; set; }
        public int ProfessionId { get; set; }
        public Profession? Profession { get; set; }
        public int NationalityId { get; set; }
        public Nationality? Nationality { get; set; }
        public int DegreeTitleId { get; set; }
        public DegreeTitle? DegreeTitle { get; set; }
        public int? ClientSegmentId { get; set; }
        public ClientSegment? ClientSegment { get; set; }
        public EmployeeDto? Creator { get; set; }
        public int BirthDistrictId { get; set; }
        public District? BirthDistrict { get; set; }
        public BranchDto? CreatorBranch { get; set; }
        public ClientAddressDto ClientAddress { get; set;}
        public DateTime CreatedAt { get; set; }
        public ClientIdentityDocumentDto ClientIdentityDocument { get; set; }
        public List<ClientDocumentMetadaDto> ClientDocuments { get; set; }
        public List<PhoneNumberDTO> PhoneNumbers { get; set; }
    }

}

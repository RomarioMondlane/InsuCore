namespace InsuCore.Shared.Models
{
    public class CustomerPersonInfo
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }           // a.FIRST_NM
        public string? MiddleName { get; set; }          // a.MIDDLE_NM
        public string? LastName { get; set; }            // a.LAST_NM
        public DateTime? BirthDate { get; set; }        // a.BIRTH_DT
        public string? Gender { get; set; }              // a.GENDER_TY
        public string? Nationality { get; set; }         // c.NATIONALITY_DESC
        public string? FatherName { get; set; }          // a.FATHERS_NM
        public string? MotherName { get; set; }          // a.MOTHERS_MAIDEN_NM
        public string? Address { get; set; }             // F.ADDR_LINE_1
        public string? NUIT { get; set; }                // h.TIN
        public string? BI { get; set; }                  // k.IDENT_NO
        public string? IssuePlace { get; set; }          // k.ISSUING_CITY
        public string? MaritalStatus { get; set; }
        public string? Contact { get; set; }             // v.CONTACT
        public DateTime? IssueDate { get; set; }        // k.ISSUE_DT
        public DateTime? ExpiryDate { get; set; }       // k.EXPIRY_DT
        public DateTime? CreatedAt { get; set; }
    }
}

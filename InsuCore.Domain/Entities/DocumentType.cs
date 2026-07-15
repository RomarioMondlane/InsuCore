namespace InsuCore.Domain.Entities
{
    public  class DocumentType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public int DocumentCategoryId { get; set; }
        public DocumentCategory DocumentCategory { get; set; }
        public bool Loadable  { get; set; }
    }
}

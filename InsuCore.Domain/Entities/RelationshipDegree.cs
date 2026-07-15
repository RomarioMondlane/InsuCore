namespace InsuCore.Domain.Entities
{
    public class RelationshipDegree
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? RelativeRelationshipTypeId { get; set; }
        public RelativeRelationshipType? RelativeRelationshipType { get; set; }
    }
}

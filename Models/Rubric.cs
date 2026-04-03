namespace middb26_2025ga32.Models
{
    // Matches ERD: Rubric(Id, Details, CloId)
    public class Rubric
    {
        public int Id { get; set; }
        public string Details { get; set; }   // rubric name/description
        public int CloId { get; set; }
        public string CloName { get; set; }   // display only
    }
}

namespace middb26_2025ga32.Models
{
    // Matches ERD: RubricLevel(Id, RubricId, Details, MeasurementLevel)
    public class RubricLevel
    {
        public int Id { get; set; }
        public int RubricId { get; set; }
        public string RubricDetails { get; set; }    // display only
        public string Details { get; set; }          // description of this level
        public string MeasurementLevel { get; set; } // e.g. "1","2","3","4" or "Exceptional" etc.
    }
}

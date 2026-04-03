using System;

namespace middb26_2025ga32.Models
{
    // Matches ERD: AssessmentComponent(Id, Name, RubricId, TotalMarks, DateCreated, DateUpdated, AssessmentId)
    public class AssessmentComponent
    {
        public int Id { get; set; }
        public int AssessmentId { get; set; }
        public string AssessmentName { get; set; }  // display only
        public string Name { get; set; }
        public int RubricId { get; set; }
        public string RubricDetails { get; set; }   // display only — maps to Rubric.Details
        public string RubricName => RubricDetails;  // alias so old code still compiles
        public decimal Marks { get; set; }          // maps to TotalMarks column
        public int MaxLevel { get; set; }           // derived: max MeasurementLevel for this rubric
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}

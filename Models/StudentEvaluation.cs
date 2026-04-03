namespace middb26_2025ga32.Models
{
    // Maps StudentResult(StudentId, AssessmentComponentId, RubricMeasurementId, EvaluationDate)
    public class StudentEvaluation
    {
        public int Id { get; set; }              // RubricMeasurementId (used as row key)
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string AssessmentName { get; set; }
        public string RubricName { get; set; }
        public int ObtainedLevel { get; set; }   // numeric value of MeasurementLevel
        public int MaxLevel { get; set; }
        public decimal ComponentMarks { get; set; }
        public decimal ObtainedMarks { get; set; }
        public int RubricLevelId { get; set; }   // FK to RubricLevel.Id
    }
}

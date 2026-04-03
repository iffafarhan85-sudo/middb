using System;

namespace middb26_2025ga32.Models
{
    // Matches ERD: Assessment(Id, Title, DateCreated, TotalMarks, TotalWeightage)
    public class Assessment
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Name => Title;           // alias for display compatibility
        public int TotalMarks { get; set; }
        public int TotalWeightage { get; set; }
        public DateTime? DateCreated { get; set; }
    }
}

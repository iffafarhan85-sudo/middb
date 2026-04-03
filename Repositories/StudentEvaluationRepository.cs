using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    // Maps to: StudentResult(StudentId, AssessmentComponentId, RubricMeasurementId, EvaluationDate)
    // Assessment table is "Assesment" (one 's')
    // Rubric PK is lowercase 'id'
    // Formula: ObtainedMarks = (CAST(rl.MeasurementLevel AS UNSIGNED) / MaxLevel) * ac.TotalMarks
    public class StudentEvaluationRepository
    {
        private string BuildSql(string where) => $@"
            SELECT sr.RubricMeasurementId,
                   sr.StudentId,
                   CONCAT(s.FirstName,' ',s.LastName)                                     AS StudentName,
                   sr.AssessmentComponentId,
                   ac.Name                                                                 AS ComponentName,
                   a.Title                                                                 AS AssessmentName,
                   r.Details                                                               AS RubricName,
                   CAST(rl.MeasurementLevel AS UNSIGNED)                                   AS ObtainedLevel,
                   COALESCE((SELECT MAX(CAST(rl2.MeasurementLevel AS UNSIGNED))
                              FROM RubricLevel rl2 WHERE rl2.RubricId=r.id), 4)            AS MaxLevel,
                   ac.TotalMarks                                                           AS ComponentMarks,
                   ROUND((CAST(rl.MeasurementLevel AS UNSIGNED) /
                          COALESCE((SELECT MAX(CAST(rl2.MeasurementLevel AS UNSIGNED))
                                     FROM RubricLevel rl2 WHERE rl2.RubricId=r.id), 4))
                         * ac.TotalMarks, 2)                                               AS ObtainedMarks,
                   sr.RubricMeasurementId                                                  AS RubricLevelId
            FROM StudentResult sr
            INNER JOIN Student             s  ON sr.StudentId             = s.Id
            INNER JOIN AssessmentComponent ac ON sr.AssessmentComponentId = ac.Id
            INNER JOIN Assesment           a  ON ac.AssessmentId          = a.Id
            INNER JOIN RubricLevel         rl ON sr.RubricMeasurementId   = rl.Id
            INNER JOIN Rubric              r  ON rl.RubricId              = r.id
            {where}
            ORDER BY s.FirstName, a.Title, ac.Name";

        public IEnumerable<StudentEvaluation> GetAll()
        {
            var list = new List<StudentEvaluation>();
            using (var rdr = DatabaseHelper.Instance.getData(BuildSql("")))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public IEnumerable<StudentEvaluation> GetByStudent(int studentId)
        {
            var list = new List<StudentEvaluation>();
            using (var rdr = DatabaseHelper.Instance.getData(
                BuildSql("WHERE sr.StudentId=@p1"),
                new MySqlParameter("@p1", studentId)))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public IEnumerable<StudentEvaluation> GetByAssessment(int assessmentId)
        {
            var list = new List<StudentEvaluation>();
            using (var rdr = DatabaseHelper.Instance.getData(
                BuildSql("WHERE ac.AssessmentId=@p1"),
                new MySqlParameter("@p1", assessmentId)))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public StudentEvaluation GetByStudentAndComponent(int studentId, int componentId)
        {
            using (var rdr = DatabaseHelper.Instance.getData(
                BuildSql("WHERE sr.StudentId=@p1 AND sr.AssessmentComponentId=@p2"),
                new MySqlParameter("@p1", studentId),
                new MySqlParameter("@p2", componentId)))
                if (rdr.Read()) return Map(rdr);
            return null;
        }

        // Saves to StudentResult — rubricLevelId is RubricLevel.Id
        public void Upsert(int studentId, int componentId, int rubricLevelId)
        {
            DatabaseHelper.Instance.Update(@"
                INSERT INTO StudentResult (StudentId, AssessmentComponentId, RubricMeasurementId, EvaluationDate)
                VALUES (@sid, @cid, @rlid, @dt)
                ON DUPLICATE KEY UPDATE RubricMeasurementId=@rlid, EvaluationDate=@dt",
                new MySqlParameter("@sid",  studentId),
                new MySqlParameter("@cid",  componentId),
                new MySqlParameter("@rlid", rubricLevelId),
                new MySqlParameter("@dt",   DateTime.Now));
        }

        private StudentEvaluation Map(MySqlDataReader r) => new StudentEvaluation
        {
            Id             = r.IsDBNull(0)  ? 0    : r.GetInt32(0),
            StudentId      = r.GetInt32(1),
            StudentName    = r.IsDBNull(2)  ? null : r.GetString(2),
            ComponentId    = r.GetInt32(3),
            ComponentName  = r.IsDBNull(4)  ? null : r.GetString(4),
            AssessmentName = r.IsDBNull(5)  ? null : r.GetString(5),
            RubricName     = r.IsDBNull(6)  ? null : r.GetString(6),
            ObtainedLevel  = r.IsDBNull(7)  ? 0    : r.GetInt32(7),
            MaxLevel       = r.IsDBNull(8)  ? 4    : r.GetInt32(8),
            ComponentMarks = r.IsDBNull(9)  ? 0    : r.GetDecimal(9),
            ObtainedMarks  = r.IsDBNull(10) ? 0    : r.GetDecimal(10),
            RubricLevelId  = r.IsDBNull(11) ? 0    : r.GetInt32(11)
        };
    }
}

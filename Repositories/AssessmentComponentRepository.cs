using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    // Real schema: AssessmentComponent(Id, Name, RubricId, TotalMarks, DateCreated, DateUpdated, AssessmentId)
    // Assessment table is spelled "Assesment" (one 's') in the DB
    // Rubric PK column is lowercase 'id'
    public class AssessmentComponentRepository
    {
        private string Q => @"
            SELECT ac.Id, ac.AssessmentId, a.Title, ac.Name, ac.RubricId, r.Details,
                   ac.TotalMarks, ac.DateCreated, ac.DateUpdated,
                   COALESCE((SELECT MAX(CAST(rl.MeasurementLevel AS UNSIGNED))
                              FROM RubricLevel rl WHERE rl.RubricId=ac.RubricId), 4) AS MaxLevel
            FROM AssessmentComponent ac
            LEFT JOIN Assesment a ON ac.AssessmentId=a.Id
            LEFT JOIN Rubric r    ON ac.RubricId=r.id";

        public IEnumerable<AssessmentComponent> GetAll()
        {
            var list = new List<AssessmentComponent>();
            using (var rdr = DatabaseHelper.Instance.getData(Q))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public IEnumerable<AssessmentComponent> GetByAssessmentId(int assessmentId)
        {
            var list = new List<AssessmentComponent>();
            using (var rdr = DatabaseHelper.Instance.getData(
                Q + " WHERE ac.AssessmentId=@aid",
                new MySqlParameter("@aid", assessmentId)))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public void Insert(AssessmentComponent ac)
        {
            int nextId;
            using (var rdr = DatabaseHelper.Instance.getData("SELECT COALESCE(MAX(Id),0)+1 FROM AssessmentComponent"))
            { rdr.Read(); nextId = rdr.GetInt32(0); }

            var now = DateTime.Now;
            DatabaseHelper.Instance.Update(
                "INSERT INTO AssessmentComponent (Id, Name, RubricId, TotalMarks, DateCreated, DateUpdated, AssessmentId) VALUES (@Id,@Name,@RId,@Marks,@DC,@DU,@AId)",
                new MySqlParameter("@Id",    nextId),
                new MySqlParameter("@Name",  ac.Name  ?? (object)DBNull.Value),
                new MySqlParameter("@RId",   ac.RubricId > 0 ? (object)ac.RubricId : DBNull.Value),
                new MySqlParameter("@Marks", ac.Marks),
                new MySqlParameter("@DC",    now),
                new MySqlParameter("@DU",    now),
                new MySqlParameter("@AId",   ac.AssessmentId));
        }

        public void Update(AssessmentComponent ac)
        {
            DatabaseHelper.Instance.Update(
                "UPDATE AssessmentComponent SET Name=@Name, RubricId=@RId, TotalMarks=@Marks, DateUpdated=@DU, AssessmentId=@AId WHERE Id=@Id",
                new MySqlParameter("@Name",  ac.Name  ?? (object)DBNull.Value),
                new MySqlParameter("@RId",   ac.RubricId > 0 ? (object)ac.RubricId : DBNull.Value),
                new MySqlParameter("@Marks", ac.Marks),
                new MySqlParameter("@DU",    DateTime.Now),
                new MySqlParameter("@AId",   ac.AssessmentId),
                new MySqlParameter("@Id",    ac.Id));
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.Instance.getConnection())
            using (var tran = conn.BeginTransaction())
            using (var cmd  = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                try
                {
                    cmd.CommandText = "DELETE FROM StudentResult WHERE AssessmentComponentId=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM AssessmentComponent WHERE Id=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        private AssessmentComponent Map(MySqlDataReader r) => new AssessmentComponent
        {
            Id             = r.GetInt32(0),
            AssessmentId   = r.GetInt32(1),
            AssessmentName = r.IsDBNull(2) ? null : r.GetString(2),
            Name           = r.IsDBNull(3) ? null : r.GetString(3),
            RubricId       = r.IsDBNull(4) ? 0    : r.GetInt32(4),
            RubricDetails  = r.IsDBNull(5) ? null : r.GetString(5),
            Marks          = r.IsDBNull(6) ? 0    : r.GetDecimal(6),
            DateCreated    = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7),
            DateUpdated    = r.IsDBNull(8) ? (DateTime?)null : r.GetDateTime(8),
            MaxLevel       = r.IsDBNull(9) ? 4    : r.GetInt32(9)
        };
    }
}

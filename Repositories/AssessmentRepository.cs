using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    // Real table: Assesment (one 's') — Id, Title, DateCreated, TotalMarks, TotalWeightage
    public class AssessmentRepository
    {
        private const string T = "Assesment"; // actual table name in DB

        public IEnumerable<Assessment> GetAll()
        {
            var list = new List<Assessment>();
            using (var rdr = DatabaseHelper.Instance.getData(
                $"SELECT Id, Title, TotalMarks, TotalWeightage, DateCreated FROM {T}"))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public Assessment GetById(int id)
        {
            using (var rdr = DatabaseHelper.Instance.getData(
                $"SELECT Id, Title, TotalMarks, TotalWeightage, DateCreated FROM {T} WHERE Id=@id",
                new MySqlParameter("@id", id)))
                if (rdr.Read()) return Map(rdr);
            return null;
        }

        public void Insert(Assessment a)
        {
            int nextId;
            using (var rdr = DatabaseHelper.Instance.getData($"SELECT COALESCE(MAX(Id),0)+1 FROM {T}"))
            { rdr.Read(); nextId = rdr.GetInt32(0); }

            DatabaseHelper.Instance.Update(
                $"INSERT INTO {T} (Id, Title, TotalMarks, TotalWeightage, DateCreated) VALUES (@Id,@Title,@TM,@TW,@DC)",
                new MySqlParameter("@Id",    nextId),
                new MySqlParameter("@Title", a.Title          ?? (object)DBNull.Value),
                new MySqlParameter("@TM",    a.TotalMarks),
                new MySqlParameter("@TW",    a.TotalWeightage),
                new MySqlParameter("@DC",    a.DateCreated    ?? (object)DBNull.Value));
        }

        public void Update(Assessment a)
        {
            DatabaseHelper.Instance.Update(
                $"UPDATE {T} SET Title=@Title, TotalMarks=@TM, TotalWeightage=@TW WHERE Id=@Id",
                new MySqlParameter("@Title", a.Title ?? (object)DBNull.Value),
                new MySqlParameter("@TM",    a.TotalMarks),
                new MySqlParameter("@TW",    a.TotalWeightage),
                new MySqlParameter("@Id",    a.Id));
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
                    // Delete child StudentResult rows first (via AssessmentComponent)
                    cmd.CommandText = $"DELETE sr FROM StudentResult sr INNER JOIN AssessmentComponent ac ON sr.AssessmentComponentId=ac.Id WHERE ac.AssessmentId=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    cmd.CommandText = "DELETE FROM AssessmentComponent WHERE AssessmentId=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    cmd.CommandText = $"DELETE FROM {T} WHERE Id=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        private Assessment Map(MySqlDataReader r) => new Assessment
        {
            Id             = r.GetInt32(0),
            Title          = r.IsDBNull(1) ? null : r.GetString(1),
            TotalMarks     = r.IsDBNull(2) ? 0    : r.GetInt32(2),
            TotalWeightage = r.IsDBNull(3) ? 0    : r.GetInt32(3),
            DateCreated    = r.IsDBNull(4) ? (DateTime?)null : r.GetDateTime(4)
        };
    }
}

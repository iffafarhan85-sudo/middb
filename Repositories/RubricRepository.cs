using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    // Real schema: Rubric(id, Details, CloId)  — PK column is lowercase 'id'
    public class RubricRepository
    {
        public IEnumerable<Rubric> GetAll()
        {
            var list = new List<Rubric>();
            var sql = "SELECT r.id, r.Details, r.CloId, c.Name FROM Rubric r LEFT JOIN Clo c ON r.CloId=c.Id";
            using (var rdr = DatabaseHelper.Instance.getData(sql))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public Rubric GetById(int id)
        {
            var sql = "SELECT r.id, r.Details, r.CloId, c.Name FROM Rubric r LEFT JOIN Clo c ON r.CloId=c.Id WHERE r.id=@id";
            using (var rdr = DatabaseHelper.Instance.getData(sql, new MySqlParameter("@id", id)))
                if (rdr.Read()) return Map(rdr);
            return null;
        }

        public void Insert(Rubric r)
        {
            int nextId;
            using (var rdr = DatabaseHelper.Instance.getData("SELECT COALESCE(MAX(id),0)+1 FROM Rubric"))
            { rdr.Read(); nextId = rdr.GetInt32(0); }

            DatabaseHelper.Instance.Update(
                "INSERT INTO Rubric (id, Details, CloId) VALUES (@id, @Details, @CloId)",
                new MySqlParameter("@id",      nextId),
                new MySqlParameter("@Details", r.Details ?? (object)DBNull.Value),
                new MySqlParameter("@CloId",   r.CloId > 0 ? (object)r.CloId : DBNull.Value));
        }

        public void Update(Rubric r)
        {
            DatabaseHelper.Instance.Update(
                "UPDATE Rubric SET Details=@Details, CloId=@CloId WHERE id=@id",
                new MySqlParameter("@Details", r.Details ?? (object)DBNull.Value),
                new MySqlParameter("@CloId",   r.CloId > 0 ? (object)r.CloId : DBNull.Value),
                new MySqlParameter("@id",      r.Id));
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
                    cmd.CommandText = "DELETE FROM RubricLevel WHERE RubricId=@id";
                    cmd.Parameters.Add(new MySqlParameter("@id", id));
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM Rubric WHERE id=@id";
                    cmd.Parameters.Add(new MySqlParameter("@id", id));
                    cmd.ExecuteNonQuery();
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        private Rubric Map(MySqlDataReader r) => new Rubric
        {
            Id      = r.GetInt32(0),
            Details = r.IsDBNull(1) ? null : r.GetString(1),
            CloId   = r.IsDBNull(2) ? 0    : r.GetInt32(2),
            CloName = r.IsDBNull(3) ? null : r.GetString(3)
        };
    }
}

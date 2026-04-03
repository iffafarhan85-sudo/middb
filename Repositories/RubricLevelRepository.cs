using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    // ERD: RubricLevel(Id, RubricId, Details, MeasurementLevel)
    public class RubricLevelRepository
    {
        public IEnumerable<RubricLevel> GetAll()
        {
            var list = new List<RubricLevel>();
            var sql = "SELECT rl.Id, rl.RubricId, r.Details, rl.Details, rl.MeasurementLevel FROM RubricLevel rl LEFT JOIN Rubric r ON rl.RubricId=r.id ORDER BY rl.RubricId, rl.MeasurementLevel";
            using (var rdr = DatabaseHelper.Instance.getData(sql))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public IEnumerable<RubricLevel> GetByRubricId(int rubricId)
        {
            var list = new List<RubricLevel>();
            var sql = "SELECT rl.Id, rl.RubricId, r.Details, rl.Details, rl.MeasurementLevel FROM RubricLevel rl LEFT JOIN Rubric r ON rl.RubricId=r.id WHERE rl.RubricId=@rid ORDER BY rl.MeasurementLevel";
            using (var rdr = DatabaseHelper.Instance.getData(sql, new MySqlParameter("@rid", rubricId)))
                while (rdr.Read()) list.Add(Map(rdr));
            return list;
        }

        public void Insert(RubricLevel rl)
        {
            // No AUTO_INCREMENT — derive next Id from MAX(Id)+1
            int nextId;
            using (var rdr = DatabaseHelper.Instance.getData("SELECT COALESCE(MAX(Id),0)+1 FROM RubricLevel"))
            { rdr.Read(); nextId = rdr.GetInt32(0); }

            DatabaseHelper.Instance.Update(
                "INSERT INTO RubricLevel (Id, RubricId, Details, MeasurementLevel) VALUES (@Id, @RubricId, @Details, @ML)",
                new MySqlParameter("@Id",       nextId),
                new MySqlParameter("@RubricId", rl.RubricId),
                new MySqlParameter("@Details",  rl.Details          ?? (object)DBNull.Value),
                new MySqlParameter("@ML",       rl.MeasurementLevel ?? (object)DBNull.Value));
        }

        public void Update(RubricLevel rl)
        {
            DatabaseHelper.Instance.Update(
                "UPDATE RubricLevel SET RubricId=@RubricId, Details=@Details, MeasurementLevel=@ML WHERE Id=@Id",
                new MySqlParameter("@RubricId", rl.RubricId),
                new MySqlParameter("@Details",  rl.Details          ?? (object)DBNull.Value),
                new MySqlParameter("@ML",       rl.MeasurementLevel ?? (object)DBNull.Value),
                new MySqlParameter("@Id",       rl.Id));
        }

        public void Delete(int id)
        {
            DatabaseHelper.Instance.Update("DELETE FROM RubricLevel WHERE Id=@Id", new MySqlParameter("@Id", id));
        }

        private RubricLevel Map(MySqlDataReader r) => new RubricLevel
        {
            Id               = r.GetInt32(0),
            RubricId         = r.GetInt32(1),
            RubricDetails    = r.IsDBNull(2) ? null : r.GetString(2),
            Details          = r.IsDBNull(3) ? null : r.GetString(3),
            MeasurementLevel = r.IsDBNull(4) ? null : r.GetString(4)
        };
    }
}

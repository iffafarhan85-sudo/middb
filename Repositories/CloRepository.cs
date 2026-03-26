using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    public class CloRepository
    {
        public IEnumerable<Clo> GetAll()
        {
            var list = new List<Clo>();
            var sql = "SELECT Id, Name, DateCreated, DateUpdated FROM Clo";
            using (var rdr = DatabaseHelper.Instance.getData(sql))
            {
                while (rdr.Read())
                {
                    list.Add(new Clo
                    {
                        Id = rdr.GetInt32(0),
                        Name = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        DateCreated = rdr.IsDBNull(2) ? (DateTime?)null : rdr.GetDateTime(2),
                        DateUpdated = rdr.IsDBNull(3) ? (DateTime?)null : rdr.GetDateTime(3)
                    });
                }
            }
            return list;
        }

        public Clo GetById(int id)
        {
            var sql = "SELECT Id, Name, DateCreated, DateUpdated FROM Clo WHERE Id=@id";
            var p = new MySqlParameter("@id", id);
            using (var rdr = DatabaseHelper.Instance.getData(sql, p))
            {
                if (rdr.Read())
                {
                    return new Clo
                    {
                        Id = rdr.GetInt32(0),
                        Name = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        DateCreated = rdr.IsDBNull(2) ? (DateTime?)null : rdr.GetDateTime(2),
                        DateUpdated = rdr.IsDBNull(3) ? (DateTime?)null : rdr.GetDateTime(3)
                    };
                }
            }
            return null;
        }

        public void Insert(Clo s)
        {
            var sql = "INSERT INTO Clo (Id, Name, DateCreated, DateUpdated) VALUES (@Id,@Name,@DateCreated,@DateUpdated)";
            var ps = new[] {
                new MySqlParameter("@Id", s.Id),
                new MySqlParameter("@Name", s.Name ?? (object)DBNull.Value),
                new MySqlParameter("@DateCreated", s.DateCreated ?? (object)DBNull.Value),
                new MySqlParameter("@DateUpdated", s.DateUpdated ?? (object)DBNull.Value)
            };
            DatabaseHelper.Instance.Update(sql, ps);
        }

        public void Update(Clo s)
        {
            var sql = "UPDATE Clo SET Name=@Name, DateCreated=@DateCreated, DateUpdated=@DateUpdated WHERE Id=@Id";
            var ps = new[] {
                new MySqlParameter("@Name", s.Name ?? (object)DBNull.Value),
                new MySqlParameter("@DateCreated", s.DateCreated ?? (object)DBNull.Value),
                new MySqlParameter("@DateUpdated", s.DateUpdated ?? (object)DBNull.Value),
                new MySqlParameter("@Id", s.Id)
            };
            DatabaseHelper.Instance.Update(sql, ps);
        }

        public void Delete(int id)
        {
            var sql = "DELETE FROM Clo WHERE Id=@Id";
            DatabaseHelper.Instance.Update(sql, new MySqlParameter("@Id", id));
        }
    }
}
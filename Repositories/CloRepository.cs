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
            using (var rdr = DatabaseHelper.Instance.getData("SELECT Id, Name, DateCreated, DateUpdated FROM Clo"))
            {
                while (rdr.Read())
                    list.Add(new Clo
                    {
                        Id          = rdr.GetInt32(0),
                        Name        = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        DateCreated = rdr.IsDBNull(2) ? (DateTime?)null : rdr.GetDateTime(2),
                        DateUpdated = rdr.IsDBNull(3) ? (DateTime?)null : rdr.GetDateTime(3)
                    });
            }
            return list;
        }

        public Clo GetById(int id)
        {
            using (var rdr = DatabaseHelper.Instance.getData("SELECT Id, Name, DateCreated, DateUpdated FROM Clo WHERE Id=@id", new MySqlParameter("@id", id)))
            {
                if (rdr.Read())
                    return new Clo
                    {
                        Id          = rdr.GetInt32(0),
                        Name        = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        DateCreated = rdr.IsDBNull(2) ? (DateTime?)null : rdr.GetDateTime(2),
                        DateUpdated = rdr.IsDBNull(3) ? (DateTime?)null : rdr.GetDateTime(3)
                    };
            }
            return null;
        }

        public void Insert(Clo s)
        {
            int nextId;
            using (var rdr = DatabaseHelper.Instance.getData("SELECT COALESCE(MAX(Id),0)+1 FROM Clo"))
            { rdr.Read(); nextId = rdr.GetInt32(0); }

            DatabaseHelper.Instance.Update(
                "INSERT INTO Clo (Id, Name, DateCreated, DateUpdated) VALUES (@Id,@Name,@DC,@DU)",
                new MySqlParameter("@Id",   nextId),
                new MySqlParameter("@Name", s.Name        ?? (object)DBNull.Value),
                new MySqlParameter("@DC",   s.DateCreated ?? (object)DBNull.Value),
                new MySqlParameter("@DU",   s.DateUpdated ?? (object)DBNull.Value));
        }

        public void Update(Clo s)
        {
            DatabaseHelper.Instance.Update(
                "UPDATE Clo SET Name=@Name, DateUpdated=@DU WHERE Id=@Id",
                new MySqlParameter("@Name", s.Name        ?? (object)DBNull.Value),
                new MySqlParameter("@DU",   s.DateUpdated ?? (object)DBNull.Value),
                new MySqlParameter("@Id",   s.Id));
        }

        public void Delete(int id)
        {
            DatabaseHelper.Instance.Update("DELETE FROM Clo WHERE Id=@Id", new MySqlParameter("@Id", id));
        }
    }
}

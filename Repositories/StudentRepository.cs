using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Repositories
{
    public class StudentRepository
    {
        public IEnumerable<Student> GetAll()
        {
            var list = new List<Student>();
            var sql = "SELECT Id, FirstName, LastName, Contact, Email, RegistrationNumber, Status FROM Student";
            using (var rdr = DatabaseHelper.Instance.getData(sql))
            {
                while (rdr.Read())
                {
                    list.Add(new Student
                    {
                        Id = rdr.GetInt32(0),
                        FirstName = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        LastName = rdr.IsDBNull(2) ? null : rdr.GetString(2),
                        Contact = rdr.IsDBNull(3) ? null : rdr.GetString(3),
                        Email = rdr.IsDBNull(4) ? null : rdr.GetString(4),
                        RegistrationNumber = rdr.IsDBNull(5) ? 0 : rdr.GetInt32(5),
                        Status = rdr.IsDBNull(6) ? null : rdr.GetString(6)
                    });
                }
            }
            return list;
        }

        public Student GetById(int id)
        {
            var sql = "SELECT Id, FirstName, LastName, Contact, Email, RegistrationNumber, Status FROM Student WHERE Id=@id";
            var p = new MySqlParameter("@id", id);
            using (var rdr = DatabaseHelper.Instance.getData(sql, p))
            {
                if (rdr.Read())
                {
                    return new Student
                    {
                        Id = rdr.GetInt32(0),
                        FirstName = rdr.IsDBNull(1) ? null : rdr.GetString(1),
                        LastName = rdr.IsDBNull(2) ? null : rdr.GetString(2),
                        Contact = rdr.IsDBNull(3) ? null : rdr.GetString(3),
                        Email = rdr.IsDBNull(4) ? null : rdr.GetString(4),
                        RegistrationNumber = rdr.IsDBNull(5) ? 0 : rdr.GetInt32(5),
                        Status = rdr.IsDBNull(6) ? null : rdr.GetString(6)
                    };
                }
            }
            return null;
        }

        public void Insert(Student s)
        {
            var sql = "INSERT INTO Student (Id, FirstName, LastName, Contact, Email, RegistrationNumber, Status) VALUES (@Id,@FirstName,@LastName,@Contact,@Email,@RegistrationNumber,@Status)";
            var ps = new[] {
                new MySqlParameter("@Id", s.Id),
                new MySqlParameter("@FirstName", s.FirstName ?? (object)DBNull.Value),
                new MySqlParameter("@LastName", s.LastName ?? (object)DBNull.Value),
                new MySqlParameter("@Contact", s.Contact ?? (object)DBNull.Value),
                new MySqlParameter("@Email", s.Email ?? (object)DBNull.Value),
                new MySqlParameter("@RegistrationNumber", s.RegistrationNumber),
                new MySqlParameter("@Status", s.Status ?? (object)DBNull.Value)
            };
            DatabaseHelper.Instance.Update(sql, ps);
        }

        public void Update(Student s)
        {
            var sql = "UPDATE Student SET FirstName=@FirstName, LastName=@LastName, Contact=@Contact, Email=@Email, RegistrationNumber=@RegistrationNumber, Status=@Status WHERE Id=@Id";
            var ps = new[] {
                new MySqlParameter("@FirstName", s.FirstName ?? (object)DBNull.Value),
                new MySqlParameter("@LastName", s.LastName ?? (object)DBNull.Value),
                new MySqlParameter("@Contact", s.Contact ?? (object)DBNull.Value),
                new MySqlParameter("@Email", s.Email ?? (object)DBNull.Value),
                new MySqlParameter("@RegistrationNumber", s.RegistrationNumber),
                new MySqlParameter("@Status", s.Status ?? (object)DBNull.Value),
                new MySqlParameter("@Id", s.Id)
            };
            DatabaseHelper.Instance.Update(sql, ps);
        }

        public void Delete(int id)
        {
            // Perform delete in a transaction: remove dependent rows first to satisfy FK constraints
            using (var conn = DatabaseHelper.Instance.getConnection())
            using (var tran = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                try
                {
                    cmd.CommandText = "DELETE FROM StudentResult WHERE StudentId=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM StudentAttendance WHERE StudentId=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM Student WHERE Id=@Id";
                    cmd.Parameters.Add(new MySqlParameter("@Id", id));
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }
                catch (MySqlException mex)
                {
                    try { tran.Rollback(); } catch { }
                    // Provide a clearer message when FK prevents delete or other DB error happens
                    throw new InvalidOperationException($"Failed to delete student (id={id}): {mex.Message}", mex);
                }
            }
        }
    }
}
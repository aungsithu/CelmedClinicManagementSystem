using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class DoctorDAL
    {
        public List<Doctor> GetAllDoctors()
        {
            var list = new List<Doctor>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT * FROM Doctors WHERE IsActive=1 ORDER BY FullName", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Doctor
                {
                    DoctorID = (int)reader["DoctorID"],
                    FullName = reader["FullName"].ToString()!,
                    Specialty = reader["Specialty"].ToString()!,
                    Phone = reader["Phone"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    IsActive = (bool)reader["IsActive"],
                });
            }
            return list;
        }

        public void AddDoctor(Doctor d)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Doctors (FullName, Specialty, Phone, Email, IsActive)
                           VALUES (@name, @spec, @phone, @email, 1)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.FullName);
            cmd.Parameters.AddWithValue("@spec", d.Specialty);
            cmd.Parameters.AddWithValue("@phone", d.Phone);
            cmd.Parameters.AddWithValue("@email", d.Email);
            cmd.ExecuteNonQuery();
        }

        public void UpdateDoctor(Doctor d)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Doctors SET FullName=@name, Specialty=@spec, 
                           Phone=@phone, Email=@email WHERE DoctorID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", d.FullName);
            cmd.Parameters.AddWithValue("@spec", d.Specialty);
            cmd.Parameters.AddWithValue("@phone", d.Phone);
            cmd.Parameters.AddWithValue("@email", d.Email);
            cmd.Parameters.AddWithValue("@id", d.DoctorID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteDoctor(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Doctors SET IsActive=0 WHERE DoctorID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
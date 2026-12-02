using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class PatientDAL
    {
        public List<Patient> GetAllPatients(string search = "")
        {
            var list = new List<Patient>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT * FROM Patients 
                           WHERE FullName LIKE @search OR Phone LIKE @search
                           ORDER BY PatientID DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Patient
                {
                    PatientID = (int)reader["PatientID"],
                    FullName = reader["FullName"].ToString()!,
                    DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? null : (DateTime?)reader["DateOfBirth"],
                    Gender = reader["Gender"].ToString()!,
                    Phone = reader["Phone"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    Address = reader["Address"].ToString()!,
                    BloodType = reader["BloodType"].ToString()!,
                });
            }
            return list;
        }

        public void AddPatient(Patient p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Patients (FullName, DateOfBirth, Gender, Phone, Email, Address, BloodType)
                           VALUES (@name, @dob, @gender, @phone, @email, @address, @blood)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.FullName);
            cmd.Parameters.AddWithValue("@dob", (object?)p.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@gender", p.Gender);
            cmd.Parameters.AddWithValue("@phone", p.Phone);
            cmd.Parameters.AddWithValue("@email", p.Email);
            cmd.Parameters.AddWithValue("@address", p.Address);
            cmd.Parameters.AddWithValue("@blood", p.BloodType);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePatient(Patient p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Patients SET FullName=@name, DateOfBirth=@dob, Gender=@gender,
                           Phone=@phone, Email=@email, Address=@address, BloodType=@blood
                           WHERE PatientID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.FullName);
            cmd.Parameters.AddWithValue("@dob", (object?)p.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@gender", p.Gender);
            cmd.Parameters.AddWithValue("@phone", p.Phone);
            cmd.Parameters.AddWithValue("@email", p.Email);
            cmd.Parameters.AddWithValue("@address", p.Address);
            cmd.Parameters.AddWithValue("@blood", p.BloodType);
            cmd.Parameters.AddWithValue("@id", p.PatientID);
            cmd.ExecuteNonQuery();
        }

        public void DeletePatient(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Patients WHERE PatientID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        public Dictionary<string, int> GetMonthlyNewPatients(int year)
        {
            var result = new Dictionary<string, int>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT MONTH(CreatedAt) AS Month,
                   COUNT(*) AS Total
                   FROM Patients
                   WHERE YEAR(CreatedAt) = @year
                   GROUP BY MONTH(CreatedAt)
                   ORDER BY MONTH(CreatedAt)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@year", year);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int month = (int)reader["Month"];
                result[new DateTime(year, month, 1).ToString("MMM")] = (int)reader["Total"];
            }
            return result;
        }
        public List<Patient> GetPatientsPaged(int pageNumber, int pageSize, string search = "")
        {
            var list = new List<Patient>();
            string where = string.IsNullOrWhiteSpace(search)
                ? ""
                : "WHERE (FullName LIKE @s OR Phone LIKE @s)";

            string sql = $@"
    SELECT * FROM (
        SELECT *, ROW_NUMBER() OVER (ORDER BY PatientID DESC) AS RowNum
        FROM Patients
        {where}
    ) AS Paged
    WHERE RowNum BETWEEN @start AND @end";

            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            cmd.Parameters.AddWithValue("@start", (pageNumber - 1) * pageSize + 1);
            cmd.Parameters.AddWithValue("@end", pageNumber * pageSize);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Patient
                {
                    PatientID = (int)r["PatientID"],
                    FullName = r["FullName"].ToString()!,
                    DateOfBirth = r["DateOfBirth"] == DBNull.Value ? null : (DateTime?)r["DateOfBirth"],
                    Gender = r["Gender"].ToString()!,
                    Phone = r["Phone"].ToString()!,
                    Email = r["Email"].ToString()!,
                    Address = r["Address"].ToString()!,
                    BloodType = r["BloodType"].ToString()!,
                });
            }
            return list;
        }

        public int GetPatientCount(string search = "")
        {
            string where = string.IsNullOrWhiteSpace(search)
                ? ""
                : "WHERE (FullName LIKE @s OR Phone LIKE @s)";

            string sql = $"SELECT COUNT(*) FROM Patients {where}";
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            return (int)cmd.ExecuteScalar();
        }
    }
}
using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class GoogleEventDAL
    {
        public void UpsertEvents(List<GoogleCalendarEvent> events)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            foreach (var e in events)
            {
                using var cmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM GoogleCalendarEvents WHERE EventID = @eid)
                        UPDATE GoogleCalendarEvents
                        SET Title      = @title,
                            StartTime  = @start,
                            EndTime    = @end,
                            Location   = @loc,
                            Notes      = @notes,
                            ColorId    = @color,
                            LastSynced = GETDATE()
                        WHERE EventID = @eid
                    ELSE
                        INSERT INTO GoogleCalendarEvents
                            (EventID, Title, StartTime, EndTime, Location, Notes, ColorId)
                        VALUES
                            (@eid, @title, @start, @end, @loc, @notes, @color)",
                    conn);
                cmd.Parameters.AddWithValue("@eid", e.EventID);
                cmd.Parameters.AddWithValue("@title", e.Title);
                cmd.Parameters.AddWithValue("@start", e.StartTime);
                cmd.Parameters.AddWithValue("@end", e.EndTime);
                cmd.Parameters.AddWithValue("@loc", (object?)e.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@notes", (object?)e.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@color", (object?)e.ColorId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public List<GoogleCalendarEvent> GetTodayEvents()
        {
            var list = new List<GoogleCalendarEvent>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT * FROM GoogleCalendarEvents
                WHERE CAST(StartTime AS DATE) = CAST(GETDATE() AS DATE)
                ORDER BY StartTime ASC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new GoogleCalendarEvent
                {
                    EventID = r["EventID"].ToString()!,
                    Title = r["Title"]?.ToString() ?? "",
                    StartTime = r["StartTime"] != DBNull.Value
                        ? (DateTime)r["StartTime"] : DateTime.Now,
                    EndTime = r["EndTime"] != DBNull.Value
                        ? (DateTime)r["EndTime"] : DateTime.Now,
                    Location = r["Location"]?.ToString() ?? "",
                    Notes = r["Notes"]?.ToString() ?? "",
                    ColorId = r["ColorId"]?.ToString() ?? "0",
                    IsAllDay = false
                });
            return list;
        }

        public List<GoogleCalendarEvent> GetByMonth(int year, int month)
        {
            var list = new List<GoogleCalendarEvent>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT * FROM GoogleCalendarEvents
                WHERE YEAR(StartTime) = @year AND MONTH(StartTime) = @month
                ORDER BY StartTime", conn);
            cmd.Parameters.AddWithValue("@year", year);
            cmd.Parameters.AddWithValue("@month", month);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new GoogleCalendarEvent
                {
                    EventID = reader["EventID"].ToString()!,
                    Title = reader["Title"].ToString()!,
                    StartTime = (DateTime)reader["StartTime"],
                    EndTime = (DateTime)reader["EndTime"],
                    Location = reader["Location"]?.ToString() ?? "",
                    Notes = reader["Notes"]?.ToString() ?? "",
                    ColorId = reader["ColorId"]?.ToString() ?? "0",
                    IsAllDay = false
                });
            return list;
        }

        public List<GoogleCalendarEvent> GetByYear(int year)
        {
            var list = new List<GoogleCalendarEvent>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT * FROM GoogleCalendarEvents
                WHERE YEAR(StartTime) = @year
                ORDER BY StartTime", conn);
            cmd.Parameters.AddWithValue("@year", year);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new GoogleCalendarEvent
                {
                    EventID = reader["EventID"].ToString()!,
                    Title = reader["Title"].ToString()!,
                    StartTime = (DateTime)reader["StartTime"],
                    EndTime = (DateTime)reader["EndTime"],
                    Location = reader["Location"]?.ToString() ?? "",
                    Notes = reader["Notes"]?.ToString() ?? "",
                    ColorId = reader["ColorId"]?.ToString() ?? "0",
                    IsAllDay = false
                });
            return list;
        }

        public void DeleteOldEvents(int daysOld = 90)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                DELETE FROM GoogleCalendarEvents
                WHERE LastSynced < DATEADD(DAY, -@days, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@days", daysOld);
            cmd.ExecuteNonQuery();
        }
    }
}
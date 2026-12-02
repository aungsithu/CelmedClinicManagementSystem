using ClinicManagementSystem.DAL;
using ClinicManagementSystem.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace ClinicManagementSystem.Database
{
    public static class GoogleCalendarService
    {
        private static CalendarService? _service;
        private static readonly string[] Scopes =
        {
            CalendarService.Scope.CalendarEvents,
            CalendarService.Scope.CalendarReadonly,
            "https://www.googleapis.com/auth/calendar.calendarlist.readonly"
        };
        private static readonly string CalendarId =
            "772taqd1mhkhkmoq2teh72p31s@group.calendar.google.com";

        public static async Task<List<string>> GetCalendarListAsync()
        {
            if (_service == null) return new();
            var list = await _service.CalendarList.List().ExecuteAsync();
            return list.Items.Select(c => $"{c.Summary} | {c.Id}").ToList();
        }

        public static async Task<bool> ConnectAsync()
        {
            try
            {
                var credPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "credentials.json");

                if (!File.Exists(credPath))
                {
                    MessageBox.Show(
                        "credentials.json not found!\nGoogle Calendar sync disabled.",
                        "Google Calendar", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                var tokenPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "GoogleToken");

                UserCredential credential;
                using (var stream = new FileStream(credPath,
                    FileMode.Open, FileAccess.Read))
                {
                    credential = await GoogleWebAuthorizationBroker
                        .AuthorizeAsync(
                            GoogleClientSecrets
                                .FromStream(stream).Secrets,
                            Scopes,
                            "user",
                            CancellationToken.None,
                            new FileDataStore(tokenPath, true));
                }

                _service = new CalendarService(
                    new BaseClientService.Initializer
                    {
                        HttpClientInitializer = credential,
                        ApplicationName = "Celmed Clinic"
                    });

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Google Calendar connection failed:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool IsConnected => _service != null;

        public static void Disconnect()
        {
            _service = null;
            // Delete token to force re-login next time
            var tokenPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "GoogleToken");
            if (Directory.Exists(tokenPath))
                Directory.Delete(tokenPath, true);
        }

        public static async Task<string?> CreateEventAsync(Appointment appt)
        {
            if (_service == null) return null;
            try
            {
                var evt = new Event
                {
                    Summary = $"🏥 {appt.PatientName} — {appt.Reason}",
                    Description = $"Patient: {appt.PatientName}\n" +
                                  $"Doctor: {appt.DoctorName}\n" +
                                  $"Reason: {appt.Reason}\n" +
                                  $"Notes: {appt.Notes}\n" +
                                  $"Status: {appt.Status}\n" +
                                  $"— Celmed Clinic",
                    Location = "Celmed Clinic, 147 Soi Inthamara 33 Yak 2, Bangkok",
                    Start = new EventDateTime
                    {
                        DateTimeDateTimeOffset = appt.AppointmentDate,
                        TimeZone = "Asia/Bangkok"
                    },
                    End = new EventDateTime
                    {
                        DateTimeDateTimeOffset = appt.AppointmentDate.AddHours(1),
                        TimeZone = "Asia/Bangkok"
                    },
                    ColorId = appt.Status == "Completed" ? "2" :
                                  appt.Status == "Cancelled" ? "11" : "1",
                    Reminders = new Event.RemindersData
                    {
                        UseDefault = false,
                        Overrides = new List<EventReminder>
                        {
                            new() { Method = "email",  Minutes = 1440 }, // 24h
                            new() { Method = "popup",  Minutes = 60   }  // 1h
                        }
                    }
                };

                var request = _service.Events.Insert(evt, CalendarId);
                var created = await request.ExecuteAsync();
                return created.Id;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create Google Calendar event:\n{ex.Message}",
                    "Google Calendar Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
        }

        public static async Task<bool> UpdateEventAsync(
    string googleEventId, Appointment appt)
        {
            if (_service == null || string.IsNullOrEmpty(googleEventId))
                return false;
            try
            {
                var evt = await _service.Events
                    .Get(CalendarId, googleEventId).ExecuteAsync();

                evt.Summary = $"🏥 {appt.PatientName} — {appt.Reason}";
                evt.Description = $"Patient: {appt.PatientName}\n" +
                                  $"Doctor: {appt.DoctorName}\n" +
                                  $"Status: {appt.Status}\n" +
                                  $"— Celmed Clinic App";
                evt.Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = appt.AppointmentDate,
                    TimeZone = "Asia/Bangkok"
                };
                evt.End = new EventDateTime
                {
                    DateTimeDateTimeOffset = appt.AppointmentDate.AddHours(1),
                    TimeZone = "Asia/Bangkok"
                };
                evt.ColorId = appt.Status == "Completed" ? "2" :
                              appt.Status == "Cancelled" ? "11" : "1";

                // Use etag for concurrency
                var request = _service.Events.Update(evt, CalendarId, googleEventId);
                request.Fields = "*";
                await request.ExecuteAsync();
                return true;
            }
            catch
            {
                // Silently fail — don't show error to user
                return false;
            }
        }

        public static async Task<bool> DeleteEventAsync(string googleEventId)
        {
            if (_service == null || string.IsNullOrEmpty(googleEventId))
                return false;
            try
            {
                await _service.Events
                    .Delete(CalendarId, googleEventId).ExecuteAsync();
                return true;
            }
            catch { return false; }
        }

        public static async Task<int> SyncAllAsync(
            List<Appointment> appointments, AppointmentDAL dal)
        {
            if (_service == null) return 0;
            int count = 0;
            foreach (var appt in appointments)
            {
                if (string.IsNullOrEmpty(appt.GoogleEventID))
                {
                    var id = await CreateEventAsync(appt);
                    if (id != null)
                    {
                        dal.SaveGoogleEventID(appt.AppointmentID, id);
                        count++;
                    }
                }
                else
                {
                    await UpdateEventAsync(appt.GoogleEventID, appt);
                    count++;
                }
            }
            return count;
        }
        public static async Task<List<GoogleCalendarEvent>> GetEventsAsync(
    DateTime from, DateTime to)
        {
            if (_service == null) return new();
            try
            {
                var allItems = new List<Google.Apis.Calendar.v3.Data.Event>();
                string? pageToken = null;

                do
                {
                    var request = _service.Events.List(CalendarId);
                    request.TimeMinDateTimeOffset = from;
                    request.TimeMaxDateTimeOffset = to;
                    request.SingleEvents = true;
                    request.MaxResults = 2500;
                    request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;
                    if (pageToken != null)
                        request.PageToken = pageToken;

                    var result = await request.ExecuteAsync();
                    if (result.Items != null)
                        allItems.AddRange(result.Items);

                    pageToken = result.NextPageToken;
                }
                while (!string.IsNullOrEmpty(pageToken));

                return allItems
                .Where(e => !(
                    (e.Description ?? "").Contains("Patient:") &&
                    (e.Description ?? "").Contains("— Celmed Clinic")
                ))
                .Select(e => new GoogleCalendarEvent
                {
                    EventID = e.Id,
                    Title = e.Summary ?? "(No title)",
                    StartTime = e.Start.DateTimeDateTimeOffset?.LocalDateTime
                                ?? DateTime.Parse(e.Start.Date!),
                    EndTime = e.End.DateTimeDateTimeOffset?.LocalDateTime
                                ?? DateTime.Parse(e.End.Date!),
                    Location = e.Location ?? "",
                    Notes = e.Description ?? "",
                    ColorId = e.ColorId ?? "0",
                    IsAllDay = e.Start.DateTimeDateTimeOffset == null
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to fetch Google Calendar events:\n{ex.Message}",
                    "Google Calendar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new();
            }
        }
    }
}
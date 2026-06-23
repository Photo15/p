using Google.Cloud.Firestore;
using TaxiConnectAssociation.Models;

namespace TaxiConnectAssociation.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;

        public FirestoreService(IConfiguration config, IWebHostEnvironment env)
        {
            var projectId = config["Firebase:ProjectId"];
            var credPath = Path.Combine(env.ContentRootPath, "serviceAccountKey.json");
            _db = new FirestoreDbBuilder
            {
                ProjectId = projectId,
                CredentialsPath = credPath
            }.Build();
        }

        // ── DRIVERS ──────────────────────────────────────────────

        public async Task<List<Driver>> GetDriversAsync()
        {
            var snap = await _db.Collection("drivers").OrderByDescending("CreatedAt").GetSnapshotAsync();
            return snap.Documents.Select(d =>
            {
                var driver = d.ConvertTo<Driver>();
                driver.Id = d.Id;
                return driver;
            }).ToList();
        }

        public async Task<Driver?> GetDriverAsync(string id)
        {
            var doc = await _db.Collection("drivers").Document(id).GetSnapshotAsync();
            if (!doc.Exists) return null;
            var driver = doc.ConvertTo<Driver>();
            driver.Id = doc.Id;
            return driver;
        }

        public async Task<string> AddDriverAsync(Driver driver)
        {
            driver.CreatedAt = Timestamp.GetCurrentTimestamp();
            var doc = await _db.Collection("drivers").AddAsync(driver);
            return doc.Id;
        }

        public async Task UpdateDriverAsync(string id, Driver driver)
        {
            // Preserve original CreatedAt
            var existing = await GetDriverAsync(id);
            driver.CreatedAt = existing?.CreatedAt ?? Timestamp.GetCurrentTimestamp();
            await _db.Collection("drivers").Document(id).SetAsync(driver);
        }

        public async Task UpdateDriverStatusAsync(string id, string status)
        {
            await _db.Collection("drivers").Document(id).UpdateAsync("Status", status);
        }

        public async Task DeleteDriverAsync(string id)
        {
            await _db.Collection("drivers").Document(id).DeleteAsync();
        }

        // ── PASSENGERS ───────────────────────────────────────────

        public async Task<List<Passenger>> GetPassengersAsync()
        {
            var snap = await _db.Collection("passengers").OrderByDescending("CreatedAt").GetSnapshotAsync();
            return snap.Documents.Select(d =>
            {
                var p = d.ConvertTo<Passenger>();
                p.Id = d.Id;
                return p;
            }).ToList();
        }

        public async Task<Passenger?> GetPassengerAsync(string id)
        {
            var doc = await _db.Collection("passengers").Document(id).GetSnapshotAsync();
            if (!doc.Exists) return null;
            var p = doc.ConvertTo<Passenger>();
            p.Id = doc.Id;
            return p;
        }

        public async Task<string> AddPassengerAsync(Passenger passenger)
        {
            passenger.CreatedAt = Timestamp.GetCurrentTimestamp();
            var doc = await _db.Collection("passengers").AddAsync(passenger);
            return doc.Id;
        }

        public async Task UpdatePassengerAsync(string id, Passenger passenger)
        {
            var existing = await GetPassengerAsync(id);
            passenger.CreatedAt = existing?.CreatedAt ?? Timestamp.GetCurrentTimestamp();
            await _db.Collection("passengers").Document(id).SetAsync(passenger);
        }

        public async Task DeletePassengerAsync(string id)
        {
            await _db.Collection("passengers").Document(id).DeleteAsync();
        }

        // ── BOOKINGS ─────────────────────────────────────────────

        public async Task<List<Booking>> GetBookingsAsync()
        {
            var snap = await _db.Collection("bookings").OrderByDescending("CreatedAt").GetSnapshotAsync();
            return snap.Documents.Select(d =>
            {
                var b = d.ConvertTo<Booking>();
                b.Id = d.Id;
                return b;
            }).ToList();
        }

        public async Task<string> AddBookingAsync(Booking booking)
        {
            booking.CreatedAt = Timestamp.GetCurrentTimestamp();
            var doc = await _db.Collection("bookings").AddAsync(booking);
            return doc.Id;
        }

        public async Task<Booking?> GetBookingAsync(string id)
        {
            var doc = await _db.Collection("bookings").Document(id).GetSnapshotAsync();
            if (!doc.Exists) return null;
            var booking = doc.ConvertTo<Booking>();
            booking.Id = doc.Id;
            return booking;
        }

        public async Task UpdateBookingStatusAsync(string id, string status)
        {
            await _db.Collection("bookings").Document(id).UpdateAsync("Status", status);
        }

        public async Task DeleteBookingAsync(string id)
        {
            await _db.Collection("bookings").Document(id).DeleteAsync();
        }

        // ── COMPLAINTS ───────────────────────────────────────────

        public async Task<List<Complaint>> GetComplaintsAsync()
        {
            var snap = await _db.Collection("complaints").OrderByDescending("CreatedAt").GetSnapshotAsync();
            return snap.Documents.Select(d =>
            {
                var c = d.ConvertTo<Complaint>();
                c.Id = d.Id;
                return c;
            }).ToList();
        }

        public async Task<string> AddComplaintAsync(Complaint complaint)
        {
            complaint.CreatedAt = Timestamp.GetCurrentTimestamp();
            var doc = await _db.Collection("complaints").AddAsync(complaint);
            return doc.Id;
        }

        public async Task UpdateComplaintStatusAsync(string id, string status)
        {
            await _db.Collection("complaints").Document(id).UpdateAsync("Status", status);
        }

        public async Task DeleteComplaintAsync(string id)
        {
            await _db.Collection("complaints").Document(id).DeleteAsync();
        }

        // ── OVERVIEW KPIs ─────────────────────────────────────────

        public async Task<OverviewStats> GetOverviewStatsAsync()
        {
            var drivers = await GetDriversAsync();
            var bookings = await GetBookingsAsync();
            var complaints = await GetComplaintsAsync();
            var passengers = await GetPassengersAsync();

            return new OverviewStats
            {
                TotalBookings = bookings.Count,
                CompletedTrips = drivers.Sum(d => d.TotalTripsCompleted),
                ActiveDrivers = drivers.Count(d => d.Status == "Active"),
                LoadingDrivers = drivers.Count(d => d.Status == "Loading"),
                DepartedDrivers = drivers.Count(d => d.Status == "Departed"),
                ArrivedDrivers = drivers.Count(d => d.Status == "Arrived"),
                OpenComplaints = complaints.Count(c => c.Status == "Pending" || c.Status == "In Progress"),
                TotalDrivers = drivers.Count,
                AvailableDrivers = drivers.Count(d => d.Status == "Available"),
                PendingDrivers = drivers.Count(d => d.Status == "Pending"),
                IdleDrivers = drivers.Count(d => d.Status == "Idle"),
                InactiveDrivers = drivers.Count(d => d.Status == "Inactive"),
                TotalPassengers = passengers.Count,
                PassengersTransported = drivers.Sum(d => d.TotalPassengersTransported),
                TotalComplaints = complaints.Count,
                ResolvedComplaints = complaints.Count(c => c.Status == "Resolved"),
                EscalatedComplaints = complaints.Count(c => c.Status == "Escalated"),
                TopRoutes = bookings
                    .Where(b => !string.IsNullOrEmpty(b.Route))
                    .GroupBy(b => b.Route)
                    .OrderByDescending(g => g.Count())
                    .Take(5)
                    .ToDictionary(g => g.Key, g => g.Count()),
                ComplaintsByCategory = complaints
                    .Where(c => !string.IsNullOrEmpty(c.Category))
                    .GroupBy(c => c.Category)
                    .OrderByDescending(g => g.Count())
                    .ToDictionary(g => g.Key, g => g.Count())
            };
        }
    }

    public class OverviewStats
    {
        public int TotalBookings { get; set; }
        public int CompletedTrips { get; set; }
        public int ActiveDrivers { get; set; }
        public int LoadingDrivers { get; set; }
        public int DepartedDrivers { get; set; }
        public int ArrivedDrivers { get; set; }
        public int AvailableDrivers { get; set; }
        public int PendingDrivers { get; set; }
        public int OpenComplaints { get; set; }
        public int TotalDrivers { get; set; }
        public int IdleDrivers { get; set; }
        public int InactiveDrivers { get; set; }
        public int TotalPassengers { get; set; }
        public int PassengersTransported { get; set; }
        public int TotalComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int EscalatedComplaints { get; set; }
        public Dictionary<string, int> TopRoutes { get; set; } = new();
        public Dictionary<string, int> ComplaintsByCategory { get; set; } = new();
    }
}

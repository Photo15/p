using Microsoft.AspNetCore.Mvc;
using TaxiConnectAssociation.Models;
using TaxiConnectAssociation.Services;

namespace TaxiConnectAssociation.Controllers
{
    public class HomeController : Controller
    {
        private readonly FirestoreService _db;

        public HomeController(FirestoreService db)
        {
            _db = db;
        }

        private IActionResult? CheckAuth()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Auth");
            return null;
        }

        // ── OVERVIEW ─────────────────────────────────────────────

        public async Task<IActionResult> Overview()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var stats = await _db.GetOverviewStatsAsync();
            return View(stats);
        }

        // ── BOOKINGS ─────────────────────────────────────────────

        public async Task<IActionResult> Bookings()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var bookings = await _db.GetBookingsAsync();
            ViewBag.Drivers = await _db.GetDriversAsync();
            ViewBag.Passengers = await _db.GetPassengersAsync();
            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> AddBooking(Booking booking)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.AddBookingAsync(booking);
            return RedirectToAction("Bookings");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookingStatus(string id, string status)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.UpdateBookingStatusAsync(id, status);
            return RedirectToAction("Bookings");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBooking(string id)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.DeleteBookingAsync(id);
            return RedirectToAction("Bookings");
        }

        // ── DRIVERS ──────────────────────────────────────────────

        public async Task<IActionResult> Drivers()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var drivers = await _db.GetDriversAsync();
            return View(drivers);
        }

        [HttpPost]
        public async Task<IActionResult> AddDriver(Driver driver)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.AddDriverAsync(driver);
            return RedirectToAction("Drivers");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDriver(string id, Driver driver)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.UpdateDriverAsync(id, driver);
            return RedirectToAction("Drivers");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDriver(string id)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.DeleteDriverAsync(id);
            return RedirectToAction("Drivers");
        }

        // ── PASSENGERS ───────────────────────────────────────────

        public async Task<IActionResult> Passengers()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var passengers = await _db.GetPassengersAsync();
            return View(passengers);
        }

        [HttpPost]
        public async Task<IActionResult> AddPassenger(Passenger passenger)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.AddPassengerAsync(passenger);
            return RedirectToAction("Passengers");
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassenger(string id, Passenger passenger)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.UpdatePassengerAsync(id, passenger);
            return RedirectToAction("Passengers");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePassenger(string id)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.DeletePassengerAsync(id);
            return RedirectToAction("Passengers");
        }

        // ── COMPLAINTS ───────────────────────────────────────────

        public async Task<IActionResult> Complaints()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var complaints = await _db.GetComplaintsAsync();
            return View(complaints);
        }

        [HttpPost]
        public async Task<IActionResult> AddComplaint(Complaint complaint)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.AddComplaintAsync(complaint);
            return RedirectToAction("Complaints");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateComplaintStatus(string id, string status)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.UpdateComplaintStatusAsync(id, status);
            return RedirectToAction("Complaints");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteComplaint(string id)
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            await _db.DeleteComplaintAsync(id);
            return RedirectToAction("Complaints");
        }

        // ── REPORTS ──────────────────────────────────────────────

        public async Task<IActionResult> Reports()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var stats = await _db.GetOverviewStatsAsync();
            return View(stats);
        }

        // ── RANK PERFORMANCE ─────────────────────────────────────

        public async Task<IActionResult> RankPerformance()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            var drivers = await _db.GetDriversAsync();
            var ranked = drivers
                .OrderByDescending(d => d.Rating * 0.5 + d.TripsToday * 0.3 + d.EarningsToday * 0.0002)
                .ToList();
            return View(ranked);
        }

        // ── SETTINGS ─────────────────────────────────────────────

        public IActionResult Settings()
        {
            var auth = CheckAuth(); if (auth != null) return auth;
            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");
            return View();
        }
    }
}

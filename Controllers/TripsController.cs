using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TripsController : Controller
    {
        private readonly TransportDbContext _context;

        public TripsController(TransportDbContext context) => _context = context;

        // FIX: Added Index method to handle the navigation menu link
        public async Task<IActionResult> Index()
        {
            var trips = await _context.Trips.ToListAsync();
            return View(trips); // This looks for Views/Trips/Index.cshtml
        }

        // ▪ d. scheduleTrip: Logic for scheduling vehicles on routes
        [HttpPost]
        public async Task<IActionResult> ScheduleTrip(int vehicleId, int routeId, DateTime departure, DateTime arrival)
        {
            var trip = new Trip
            {
                VehicleID = vehicleId,
                RouteID = routeId,
                DepartureDate = departure,
                ArrivalDate = arrival,
                Status = "Scheduled"
            };
            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            // Redirect back to Index so you can see the new trip in the list
            return RedirectToAction(nameof(Index));
        }

        // ▪ e. cancelTrip: Update status to 'Cancelled'
        [HttpPost]
        public async Task<IActionResult> CancelTrip(int tripId)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null) return NotFound();

            trip.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ▪ h. allocateDriver: Assign a driver ID to a specific trip
        [HttpPost]
        public async Task<IActionResult> AllocateDriver(int tripId, int driverId)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null) return NotFound();

            // Uncomment the line below once DriverID is added to your Trip model
            // trip.DriverID = driverId; 

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ▪ i. deallocateDriver: Remove driver from a trip
        [HttpPost]
        public async Task<IActionResult> DeallocateDriver(int tripId)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null) return NotFound();

            // Logic: Set DriverID to null
            // trip.DriverID = null; 

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ▪ l. getAvailableDrivers: Logic for fetching drivers not currently on a trip
        [HttpGet]
        public async Task<IActionResult> GetAvailableDrivers()
        {
            // Placeholder logic until Driver entity is confirmed in DbContext
            var availableDrivers = await _context.Passengers.ToListAsync(); // Replace with Drivers table
            return View("AvailableDrivers", availableDrivers);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportManagement.Data;
using TransportManagement.Models;
using TransportManagement.Exceptions;

namespace TransportManagement.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly TransportDbContext _context;

        public VehiclesController(TransportDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return View(vehicles);
        }

        // UPDATED: Now handles the exception locally to show your custom error page
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var vehicle = await _context.Vehicles
                    .FirstOrDefaultAsync(v => v.VehicleID == id);

                if (vehicle == null)
                {
                    // This moves execution to the catch block
                    throw new VehicleNotFoundException($"Vehicle ID {id} does not exist.");
                }

                return View(vehicle);
            }
            catch (VehicleNotFoundException ex)
            {
                // Passing the message to ViewData so Error.cshtml can display it
                ViewData["ErrorMessage"] = ex.Message;
                return View("Error"); 
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVehicle(Vehicle vehicle)
        {
            if (ModelState.IsValid)
            {
                _context.Vehicles.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Index", await _context.Vehicles.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVehicle(Vehicle vehicle)
        {
            try 
            {
                var exists = await _context.Vehicles.AnyAsync(v => v.VehicleID == vehicle.VehicleID);
                if (!exists)
                {
                    throw new VehicleNotFoundException($"Cannot update: Vehicle with ID {vehicle.VehicleID} not found.");
                }

                _context.Update(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (VehicleNotFoundException ex)
            {
                ViewData["ErrorMessage"] = ex.Message;
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVehicle(int vehicleId)
        {
            try
            {
                var vehicle = await _context.Vehicles.FindAsync(vehicleId);
                if (vehicle == null)
                {
                    throw new VehicleNotFoundException($"Cannot delete: Vehicle with ID {vehicleId} not found.");
                }

                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (VehicleNotFoundException ex)
            {
                ViewData["ErrorMessage"] = ex.Message;
                return View("Error");
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly TransportDbContext _context;

        public VehiclesController(TransportDbContext context) => _context = context;

        // FIX: Added Index method so clicking "Vehicles" in your navbar works!
        public async Task<IActionResult> Index()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return View(vehicles); // This looks for Views/Vehicles/Index.cshtml
        }

        // ▪ Adding vehicles
        [HttpPost]
        public async Task<IActionResult> AddVehicle(Vehicle vehicle)
        {
            if (ModelState.IsValid)
            {
                _context.Vehicles.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // Returns to the list page
            }
            return View("Index", await _context.Vehicles.ToListAsync());
        }

        // ▪ Updating vehicles
        [HttpPost]
        public async Task<IActionResult> UpdateVehicle(Vehicle vehicle)
        {
            if (!_context.Vehicles.Any(v => v.VehicleID == vehicle.VehicleID))
            {
                // This will be replaced by your custom VehicleNotFoundException later
                throw new Exception("VehicleNotFoundException");
            }

            _context.Update(vehicle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ▪ Deleting vehicles
        [HttpPost]
        public async Task<IActionResult> DeleteVehicle(int vehicleId)
        {
            var vehicle = await _context.Vehicles.FindAsync(vehicleId);
            if (vehicle == null)
            {
                throw new Exception("VehicleNotFoundException");
            }

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
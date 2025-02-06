using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GasStation.Data;
using GasStation.Models;
using GasStation.ViewModels;

namespace GasStation.Controllers
{
    public class StationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Display the station registration form
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult RegisterStation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RegisterStation(Station station)
        {
                // Add the new station to the database
                _context.Stations.Add(station);
                await _context.SaveChangesAsync();

                // Redirect to the station details page
                return RedirectToAction("StationsList", station);
        }

        // GET: Read all stations
        [AllowAnonymous]
        public IActionResult StationsList()
        {
            var stations = _context.Stations.ToList();
            return View(stations);
        }
        
        public async Task<IActionResult> StationDetails(int id)
        {
            var station = await _context.Stations.FindAsync(id);
            if (station == null)
            {
                return NotFound();
            }
            return View("StationDetails", station);
        }

        [Authorize(Roles = "SuperAdmin, Manager")] 
        public async Task<IActionResult> EditStation(int id)
        {
            var station = await _context.Stations.FindAsync(id);
            if (station == null)
            {
                return NotFound();
            }
            return View("EditStation");
        }

        // POST: Update station
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStation(int id, Station station)
        {
                // Retrieve the entity from the database
                var entityToUpdate = await _context.Stations.FindAsync(id);

                var userRole = User.IsInRole("SuperAdmin") ? "SuperAdmin" : User.IsInRole("Manager") ? "Manager" : null;

                if (userRole == "SuperAdmin")
                {
                    // SuperAdmin updates Address and Location
                    entityToUpdate.Address = station.Address;
                    entityToUpdate.Location = station.Location;

                    _context.Entry(entityToUpdate).Property(e => e.Address).IsModified = true;
                    _context.Entry(entityToUpdate).Property(e => e.Location).IsModified = true;
                }
                else if (userRole == "Manager")
                {
                    // Manager updates DieselAmount and PetrolAmount
                    entityToUpdate.DieselAmount = station.DieselAmount;
                    entityToUpdate.PetrolAmount = station.PetrolAmount;

                    _context.Entry(entityToUpdate).Property(e => e.DieselAmount).IsModified = true;
                    _context.Entry(entityToUpdate).Property(e => e.PetrolAmount).IsModified = true;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("StationDetails", new { id = entityToUpdate.StationId });
        }

        // POST:  Delete the station
        [Authorize(Roles ="SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var station = await _context.Stations.FindAsync(id);
            if (station != null)
            {
                _context.Stations.Remove(station);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("StationsList");
        }
    }
}

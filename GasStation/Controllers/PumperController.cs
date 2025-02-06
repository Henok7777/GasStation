using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GasStation.Data;

namespace YourNamespace.Controllers
{
    [Authorize(Roles = "Pumper")] 
    public class PumperController : Controller
    {
        private readonly ApplicationDbContext _context;
        protected decimal Quantity;
        public PumperController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Fetch orders for the assigned station
        public async Task<IActionResult> Orders()
        {
            var pumperId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // Retrieve the station the pumper is assigned to
            var assignment = await _context.Pumpers
                .Include(p => p.Station)
                .FirstOrDefaultAsync(p => p.UserId == pumperId);

            if (assignment == null)
            {
                return Unauthorized(); // Pumper is not assigned to a station
            }

            // Get orders for this station
            var orders = await _context.Orders
                .Where(o => o.StationID == assignment.StationId)
                .Include(o => o.Product)
                .Include(o => o.Customer)
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ServeOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            // Retrieve the station
            var station = await _context.Stations.FindAsync(order.StationID);
            if (station == null)
            {
                return NotFound();
            }

            // Determine which gas type to reduce based on customer's desired quantity
            if (order.Product.GasType.ToLower().Contains("diesel"))
            {
                if (station.DieselAmount < Quantity)
                {
                    return BadRequest("Not enough diesel available to fulfill this order.");
                }
                station.DieselAmount -= Quantity;
            }
            else if (order.Product.GasType.ToLower().Contains("petrol"))
            {
                if (station.PetrolAmount < Quantity)
                {
                    return BadRequest("Not enough petrol available to fulfill this order.");
                }
                station.PetrolAmount -= Quantity;
            }
            else
            {
                return BadRequest("Unknown fuel type. Cannot process the order.");
            }

            // Remove the served order
            _context.Orders.Remove(order);

            // Update the station inventory
            _context.Stations.Update(station);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Orders));
        }

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GasStation.Data;
using GasStation.Models;

namespace GasStation.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult QueueDensity(int stationId)
        {
            var orders = _context.Orders
                .Where(o => o.StationID == stationId)
                .Select(o => new
                {
                    o.OrderID,
                    o.CustomerId,
                    CustomerName = o.Customer.FullName,
                    o.Station.StationName,
                    o.Product.GasType,
                    o.OrderTimeStamp
                })
                .ToList();

            return View(orders);
        }

        // GET: Display the order creation form for a specific station
        [Authorize(Roles = "Customer")]
        public IActionResult CreateOrder(int stationId)
        {
            // Automatically assign the station ID
            ViewBag.StationId = stationId;

            // Fetch available gas types for the selected station
            var gasTypes = _context.Products
                .Select(p => p.GasType)
                .Distinct()
                .ToList();

            ViewBag.GasTypes = gasTypes; // Pass gas types to the view
            return View();
        }

        // POST: Create a new order for a specific station
        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(int stationId, string gasType)
        {
            // Validate that the station exists
            var stationExists = _context.Stations.Any(s => s.StationId == stationId);
            if (!stationExists)
            {
                ModelState.AddModelError("StationID", "Invalid station selected.");
                ViewBag.GasTypes = _context.Products.Select(p => p.GasType).Distinct().ToList();
                ViewBag.StationId = stationId;
                return View();
            }

            if (ModelState.IsValid)
            {
                // Find the product based on the selected gas type
                var product = _context.Products.FirstOrDefault(p => p.GasType == gasType);
                if (product == null)
                {
                    ModelState.AddModelError("GasType", "Invalid gas type selected.");
                    ViewBag.GasTypes = _context.Products.Select(p => p.GasType).Distinct().ToList();
                    ViewBag.StationId = stationId;
                    return View();
                }

                // Create the order
                var order = new Order
                {
                    StationID = stationId,
                    CustomerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value), // Set CustomerId to the logged-in user's ID
                    ProductID = product.ProductId, // Automatically assign ProductId based on gas type
                    OrderTimeStamp = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction("QueueDensity", stationId);
            }

            // If the model state is invalid, return to the form with validation errors
            ViewBag.GasTypes = _context.Products.Select(p => p.GasType).Distinct().ToList();
            ViewBag.StationId = stationId;
            return View();
        }

        // POST: Order/Delete/{id} (Delete an order - Customers only)
        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null || order.CustomerId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value))
            {
                return Unauthorized();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

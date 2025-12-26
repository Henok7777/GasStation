using System.Security.Claims;
using GasStation.Data;
using GasStation.Models;
using GasStation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GasStation.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public SuperAdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IActionResult RegisterManager()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterManager(ManagerAndPumperRegisterViewModel model)
        {
            // Check if the provided StationId exists
            var station = await _context.Stations.FindAsync(model.StationId);
            if (station == null)
            {
                ModelState.AddModelError("StationId", "The selected station does not exist.");
                return View(model);
            }

            // Create the manager as an ApplicationUser
            var manager = new ApplicationUser
            {
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                UserName = model.Username,
                RegisteredById = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                CreatedTime = DateTime.Now,
                ForcePasswordChange = true,
            };

            var result = await _userManager.CreateAsync(manager, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(manager, "Manager");
                return RedirectToAction("StationsList", "Station");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
    }
}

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

        public SuperAdminController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ApplicationDbContext context)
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
            //if (ModelState.IsValid)
            //{
                // Check if the provided StationId exists
                var station = await _context.Stations.FindAsync(model.StationId);
                if (station == null)
                {
                    ModelState.AddModelError("StationId", "The selected station does not exist.");
                    return View(model);
                }

                // Proceed to create the manager
                var manager = new Manager
                {
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    UserName = model.Username,
                    //StationId = model.StationId,
                    RegisteredById = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                    CreatedTime = DateTime.Now,
                    ForcePasswordChange = true, // Enforce password change

                };

                var result = await _userManager.CreateAsync(manager, model.Password); // Create the manager BUT like normal user
                if (result.Succeeded) 
                {
                    // Proceed to Assign Manager to Stations Within Different table for  retrieve purpose
                    var assignment = new Manager
                    {
                        StationId = model.StationId,
                        ManagerId = manager.Id,
                        AssignedBy = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value),
                        AssignedDate = DateTime.Now
                    };
                    
                    //Assign Manager to Stations Within Different table for  retrieve purpose
                    _context.Managers.Add(assignment);
                    await _context.SaveChangesAsync();
                    await _userManager.AddToRoleAsync(manager, "Manager"); // Assign the role
                    return RedirectToAction("StationsList", "Station");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            //}
            return View(model);
        }
    }
}

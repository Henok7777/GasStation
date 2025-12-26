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
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        //private readonly UserManager<Manager> _managerManager;
        //private readonly UserManager<Pumper> _pumperManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public ManagerController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            //UserManager<Manager> managerManager,
            //UserManager<Pumper> pumperManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            //_managerManager = managerManager;
            //_pumperManager = pumperManager;
            _context = context;
        }

        public IActionResult RegisterPumper()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPumper(ManagerAndPumperRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Retrieve the current manager's ID from the logged-in user
                var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                // Fetch the manager's StationId
                var manager = await _context.Users.FirstOrDefaultAsync(m => m.Id == managerId);
                if (manager == null)
                {
                    ModelState.AddModelError("", "Manager not found.");
                    return View(model);
                }

                // Insert Pumper to User Table
                var pumper = new ApplicationUser
                {
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    UserName = model.Username,
                    //StationId = manager.StationId, // Automatically inherit the manager's StationId
                    RegisteredById = managerId,    // Set the manager as the registrar
                    CreatedTime = DateTime.Now,
                    ForcePasswordChange = true // Enforce password change
                };

                var result = await _userManager.CreateAsync(pumper, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(pumper, "Pumper");
                    
                    // Assign Pumper to Stations Within Different table for  retrieve purpose
                    var assignment = new ApplicationUser
                    {
                        //StationId = manager.StationId,
                        Id = pumper.Id,
                        RegisteredById = managerId,
                    };
                    _context.Users.Add(assignment);
                    await _context.SaveChangesAsync();
                    
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }
    }
}

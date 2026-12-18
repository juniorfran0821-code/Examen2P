using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PrimeVideoApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var userRoles = new Dictionary<string, IList<string>>();

            foreach (var user in users)
                userRoles[user.Id] = await _userManager.GetRolesAsync(user);

            ViewBag.UserRoles = userRoles;
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(users);
        }

        // POST: /Admin/AsignarRol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarRol(string userId, string rol)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && await _roleManager.RoleExistsAsync(rol))
            {
                if (!await _userManager.IsInRoleAsync(user, rol))
                    await _userManager.AddToRoleAsync(user, rol);
            }
            return RedirectToAction("Index");
        }

        // POST: /Admin/QuitarRol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuitarRol(string userId, string rol)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
                await _userManager.RemoveFromRoleAsync(user, rol);

            return RedirectToAction("Index");
        }
    }
}

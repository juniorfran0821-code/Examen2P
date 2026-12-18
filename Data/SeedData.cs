using Microsoft.AspNetCore.Identity;

namespace PrimeVideoApp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Crear roles si no existen
            string[] roles = { "Administrador", "Consulta" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Crear usuario Administrador — o asignar rol si ya existe
            var adminEmail = "admin@primevideo.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
            }
            if (!await userManager.IsInRoleAsync(admin, "Administrador"))
                await userManager.AddToRoleAsync(admin, "Administrador");

            // Crear usuario Consulta — o asignar rol si ya existe
            var consultaEmail = "consulta@primevideo.com";
            var consulta = await userManager.FindByEmailAsync(consultaEmail);
            if (consulta == null)
            {
                consulta = new IdentityUser
                {
                    UserName = consultaEmail,
                    Email = consultaEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(consulta, "Consulta@123");
            }
            if (!await userManager.IsInRoleAsync(consulta, "Consulta"))
                await userManager.AddToRoleAsync(consulta, "Consulta");

            // Crear usuario Administrador2 — rol Administrador
            var admin2Email = "administrador2@primevideo.com";
            var admin2 = await userManager.FindByEmailAsync(admin2Email);
            if (admin2 == null)
            {
                admin2 = new IdentityUser
                {
                    UserName = admin2Email,
                    Email = admin2Email,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin2, "Admin2@123");
            }
            if (!await userManager.IsInRoleAsync(admin2, "Administrador"))
                await userManager.AddToRoleAsync(admin2, "Administrador");
        }
    }
}

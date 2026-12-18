using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────
// 1. Contexto Database First — PrimeVideo (catálogo, solo lectura)
// ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<PrimeVideoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoConnection")));

// ──────────────────────────────────────────────────────────────
// 2. Contexto Identity — separado del Database First
// ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IdentityConnection")));

// ──────────────────────────────────────────────────────────────
// 3. ASP.NET Core Identity con soporte de roles
// ──────────────────────────────────────────────────────────────
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
})
.AddEntityFrameworkStores<AppIdentityDbContext>()
.AddDefaultTokenProviders();

// ──────────────────────────────────────────────────────────────
// 4. Rutas de autenticación y acceso denegado
// ──────────────────────────────────────────────────────────────
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// ──────────────────────────────────────────────────────────────
// 5. MVC + Razor Pages (Identity UI)
// ──────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// ──────────────────────────────────────────────────────────────
// 6. Pipeline de middlewares
// ──────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

// ──────────────────────────────────────────────────────────────
// 7. Seed: crea roles Administrador/Consulta y usuario admin
// ──────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

app.Run();

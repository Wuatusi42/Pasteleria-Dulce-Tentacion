var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// Agregar sesiones para el login manual
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();  // ← IMPORTANTE: antes de UseAuthorization
app.UseAuthorization();

// Ruta por defecto: manda al Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
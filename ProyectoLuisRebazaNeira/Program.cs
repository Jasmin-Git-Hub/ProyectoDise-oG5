
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.Services;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllersWithViews();
builder.Services.AddScoped<CitaDisponibilidadService>();


var cadenaSQL = builder.Configuration.GetConnectionString("CadenaSQL")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'CadenaSQL'.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(cadenaSQL));


builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();


builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});




builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Login";
        options.AccessDeniedPath = "/Login/AccesoDenegado";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;

        options.Cookie.Name = "ProyectoLuisRebaza.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });


builder.Services.AddAuthorization();


var app = builder.Build();
//Se crea el administrador inicial de manera temporal 

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var servicios = scope.ServiceProvider;

        var contexto = servicios.GetRequiredService<AppDbContext>();

        var passwordHasher = servicios
            .GetRequiredService<IPasswordHasher<Usuario>>();

        var configuracion = servicios
            .GetRequiredService<IConfiguration>();

        string? correoAdmin =
            configuracion["AdministradorInicial:Correo"];

        string? contrasenaInicial =
            configuracion["AdministradorInicial:Contrasena"];

        if (string.IsNullOrWhiteSpace(correoAdmin) ||
            string.IsNullOrWhiteSpace(contrasenaInicial))
        {
            throw new InvalidOperationException(
                "No se configuraron las credenciales del administrador."
            );
        }

        bool usuarioExiste = await contexto.Usuarios
            .AnyAsync(u => u.Correo == correoAdmin);

        if (!usuarioExiste)
        {

            var rolAdministrador = await contexto.Roles
                .FirstOrDefaultAsync(r =>
                    r.NombreRol == "Administrador");

            if (rolAdministrador == null)
            {
                throw new InvalidOperationException(
                    "No existe el rol Administrador en la base de datos."
                );
            }

            Usuario administrador = new Usuario
            {
                Nombres = "Administrador",
                Apellidos = "Sistema",
                Correo = correoAdmin,
                PasswordHash = string.Empty,
                Telefono = null,
                Activo = true,
                FechaCreacion = DateTime.Now,
                IdRol = rolAdministrador.IdRol,
                IdCarrera = null
            };

            administrador.PasswordHash =
                passwordHasher.HashPassword(
                    administrador,
                    contrasenaInicial
                );

            contexto.Usuarios.Add(administrador);

            await contexto.SaveChangesAsync();

            Console.WriteLine(
                "Administrador inicial creado correctamente."
            );
        }
        else
        {
            Console.WriteLine(
                "La cuenta de administrador ya existe."
            );
        }
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

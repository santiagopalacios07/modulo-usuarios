using Microsoft.EntityFrameworkCore;
using SICABER.Data;

var builder = WebApplication.CreateBuilder(args);

// Configurar la base de datos (DbContext)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("conexion")));

// Configurar sesiones para el login
builder.Services.AddSession();

// Agregar controladores y vistas
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configurar el pipeline de la app
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Activar sesiones
app.UseSession();
app.UseAuthorization();

// Rutas por defecto (MVC)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- INICIO: CÓDIGO PARA CREAR EL ADMINISTRADOR INICIAL (Seeding) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    // 1. Verificar si ya hay usuarios en la base de datos
    if (!context.Usuarios.Any())
    {
        // 2. Definir el usuario Admin inicial
        var admin = new SICABER.Models.Usuario
        {
            NombreCompleto = "Administrador Principal",
            Correo = "admin@sicaber.com", // <--- 🔑 CORREO DE ACCESO
            Password = "PasswordSegura123", // <--- 🔑 CONTRASEÑA DE ACCESO
            Estado = true,
            Rol = "Administrador" // <--- ROL DE ADMINISTRADOR
        };

        // 3. Agregar el administrador y guardar cambios
        context.Usuarios.Add(admin);
        context.SaveChanges();
        Console.WriteLine("✅ Usuario Administrador inicial creado exitosamente.");
    }
    else
    {
        Console.WriteLine("ℹ️ Ya existen usuarios en la base de datos. No se creó el admin inicial.");
    }
}
// --- FIN: CÓDIGO PARA CREAR EL ADMINISTRADOR INICIAL (Seeding) ---

app.Run();
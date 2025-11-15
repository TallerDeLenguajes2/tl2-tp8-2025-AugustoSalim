var builder = WebApplication.CreateBuilder(args); 
// Crea el "builder" de la aplicación, que se usa para configurar servicios y dependencias.

builder.Services.AddControllersWithViews(); 
// Agrega soporte para controladores y vistas MVC a la aplicación.

var app = builder.Build(); 
// Construye la aplicación con la configuración anterior.

// Configura el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); 
    // Si no estamos en desarrollo, redirige errores a una página de error.
    app.UseHsts(); 
    // Agrega cabeceras de seguridad HSTS (solo para HTTPS).
}

app.UseHttpsRedirection(); 
// Redirige automáticamente de HTTP a HTTPS.
app.UseStaticFiles(); 
// Permite servir archivos estáticos (css, js, imágenes) desde wwwroot.

app.UseRouting(); 
// Habilita el sistema de enrutamiento de ASP.NET Core.

app.UseAuthorization(); 
// Agrega middleware de autorización (aunque aún no estás usando roles o políticas).

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); 
// Define la ruta por defecto: HomeController y su acción Index si no se especifica nada.

app.Run(); 
// Ejecuta la aplicación.

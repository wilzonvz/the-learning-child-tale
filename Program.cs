using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Data;
using TheLearningChildTale.RazorPages.Services;

var builder = WebApplication.CreateBuilder(args);

// Render (y muchos PaaS) indican el puerto real en la variable PORT.
if (int.TryParse(Environment.GetEnvironmentVariable("PORT"), out var puerto) && puerto > 0)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{puerto}");
}

builder.Services.AddRazorPages();
builder.Services.AddAntiforgery(opciones => opciones.HeaderName = "RequestVerificationToken");

// SQLite: ruta relativa a la carpeta de la aplicación, o absoluta si se indica
// (por ejemplo /data/tlct.db al montar un disco persistente en Render).
var rutaBaseDatos = builder.Configuration["DatabasePath"];
if (string.IsNullOrWhiteSpace(rutaBaseDatos))
{
    rutaBaseDatos = "tlct.db";
}
if (!Path.IsPathRooted(rutaBaseDatos))
{
    rutaBaseDatos = Path.Combine(builder.Environment.ContentRootPath, rutaBaseDatos);
}
var directorioBaseDatos = Path.GetDirectoryName(rutaBaseDatos);
if (!string.IsNullOrEmpty(directorioBaseDatos))
{
    Directory.CreateDirectory(directorioBaseDatos);
}

builder.Services.AddDbContext<ApplicationDbContext>(
    opciones => opciones.UseSqlite($"Data Source={rutaBaseDatos}"));
builder.Services.AddScoped<FavoritoService>();

var app = builder.Build();

// Crea el esquema y carga los 27 cuentos la primera vez que arranca.
using (var ambito = app.Services.CreateScope())
{
    var db = ambito.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!await db.Cuentos.AnyAsync())
    {
        db.Cuentos.AddRange(SeedData.ObtenerCuentos());
        await db.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    // En Render el proxy termina TLS y sirve HTTPS; no redirigimos aquí para
    // evitar bucles de redirección entre el proxy y el contenedor.
}
else
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

// Cookie anónima que identifica al visitante y permite guardar favoritos en BD.
app.Use(async (contexto, siguiente) =>
{
    if (!contexto.Request.Cookies.TryGetValue(Visitante.Cookie, out var id) ||
        string.IsNullOrWhiteSpace(id))
    {
        id = Guid.NewGuid().ToString("N");
        contexto.Response.Cookies.Append(Visitante.Cookie, id, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = contexto.Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        });
    }

    contexto.Items[Visitante.ItemHttp] = id;
    await siguiente();
});

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

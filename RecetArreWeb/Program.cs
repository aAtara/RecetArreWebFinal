// =====================================================================
// Program.cs — Punto de arranque de la app Blazor WebAssembly.
// Se configura el host, el HttpClient global (con handler de auth para
// inyectar el JWT en cada request), los servicios de dominio y el sistema
// de autorización basado en el AuthStateProvider propio.
// =====================================================================

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using RecetArreWeb;
using RecetArreWeb.Services;
using RecetArreWeb.Auth;
using RecetArreWeb.Handlers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Componentes raíz: <App/> monta el router principal y <HeadOutlet/> deja
// que las páginas inyecten tags en el <head> (por ejemplo <PageTitle>).
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ---------------------------------------------------------------------
// HttpClient + handler de autorización
// ---------------------------------------------------------------------
// Todas las llamadas HTTP de la app pasan por AuthorizationMessageHandler.
// Ese handler lee el JWT desde el TokenService y lo agrega como header
// "Authorization: Bearer ..." automáticamente, así los servicios no
// tienen que preocuparse por adjuntar el token a mano.
builder.Services.AddScoped<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
{
    // Se arma manualmente la cadena de handlers: nuestro handler de auth
    // envuelve al HttpClientHandler estándar del navegador.
    var handler = sp.GetRequiredService<AuthorizationMessageHandler>();
    handler.InnerHandler = new HttpClientHandler();

    // BaseAddress apunta a la API de RecetArre (en desarrollo, Kestrel
    // local con HTTPS en el puerto 7019). Para producción se debería
    // cambiar por la URL pública.
    var httpClient = new HttpClient(handler)
    {
        BaseAddress = new Uri("https://localhost:7019/")
    };

    return httpClient;
});

// ---------------------------------------------------------------------
// Servicios de dominio (un service por recurso de la API)
// ---------------------------------------------------------------------
builder.Services.AddScoped<ITokenService, TokenService>();           // Guarda/lee el JWT en localStorage
builder.Services.AddScoped<IAuthService, AuthService>();             // Login, registro y renovación de token
builder.Services.AddScoped<ICategoriaService, CategoriaService>();   // CRUD de categorías
builder.Services.AddScoped<IIngredienteService, IngredienteService>();// CRUD de ingredientes
builder.Services.AddScoped<IRecetaService, RecetaService>();         // CRUD de recetas
builder.Services.AddScoped<IComentarioService, ComentarioService>(); // Comentarios por receta
builder.Services.AddScoped<IRatingService, RatingService>();         // Calificaciones por receta
builder.Services.AddScoped<IMedallaService, MedallaService>();       // Catálogo y progreso de medallas

// ---------------------------------------------------------------------
// Autenticación / Autorización
// ---------------------------------------------------------------------
// AddAuthorizationCore habilita los atributos [Authorize] y el
// <AuthorizeView> en los componentes. AuthStateProvider es nuestra
// implementación que decodifica el JWT guardado en localStorage y
// expone los claims al resto de la app.
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();

await builder.Build().RunAsync();

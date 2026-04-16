using Microsoft.JSInterop;

namespace RecetArreWeb.Services
{
    /// <summary>
    /// Abstracción sobre el storage del JWT. La implementación actual
    /// usa <c>localStorage</c> del navegador vía JSInterop. Separar esto
    /// detrás de una interfaz facilita testear y permitiría cambiar a
    /// sessionStorage o memoria si alguna vez hiciera falta.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>Persiste el token y su fecha de expiración.</summary>
        Task GuardarToken(string token, DateTime expiracion);

        /// <summary>Devuelve el token vigente, o null si no hay o expiró.</summary>
        Task<string?> ObtenerToken();

        /// <summary>Devuelve la fecha UTC de expiración del token actual.</summary>
        Task<DateTime?> ObtenerExpiracion();

        /// <summary>True si hay un token no expirado en localStorage.</summary>
        Task<bool> EstaAutenticado();

        /// <summary>Borra token y expiración (logout o token vencido).</summary>
        Task EliminarToken();
    }

    /// <summary>
    /// Implementación del <see cref="ITokenService"/> sobre
    /// <c>window.localStorage</c>. Usa JSInterop para leer/escribir.
    /// </summary>
    public class TokenService : ITokenService
    {
        private readonly IJSRuntime jsRuntime;
        private const string TOKEN_KEY = "authToken";
        private const string EXPIRACION_KEY = "tokenExpiracion";

        public TokenService(IJSRuntime jsRuntime)
        {
            this.jsRuntime = jsRuntime;
        }

        public async Task GuardarToken(string token, DateTime expiracion)
        {
            // Se guarda la expiración en formato ISO 8601 ("o") para poder
            // reparsearla sin ambigüedad de zona horaria.
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", TOKEN_KEY, token);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", EXPIRACION_KEY, expiracion.ToString("o"));
        }

        public async Task<string?> ObtenerToken()
        {
            try
            {
                var token = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", TOKEN_KEY);
                
                if (string.IsNullOrEmpty(token))
                    return null;

                // Chequeo de expiración del lado del cliente: si ya venció,
                // limpiamos localStorage para evitar que el resto de la app
                // intente usar un token muerto. El backend igual valida por
                // su cuenta, pero así ahorramos una 401 segura.
                var expiracion = await ObtenerExpiracion();
                if (expiracion.HasValue && expiracion.Value < DateTime.UtcNow)
                {
                    await EliminarToken();
                    return null;
                }

                return token;
            }
            catch
            {
                return null;
            }
        }

        public async Task<DateTime?> ObtenerExpiracion()
        {
            try
            {
                var expiracionStr = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", EXPIRACION_KEY);
                
                if (string.IsNullOrEmpty(expiracionStr))
                    return null;

                if (DateTime.TryParse(expiracionStr, out var expiracion))
                    return expiracion;

                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> EstaAutenticado()
        {
            var token = await ObtenerToken();
            return !string.IsNullOrEmpty(token);
        }

        public async Task EliminarToken()
        {
            await jsRuntime.InvokeVoidAsync("localStorage.removeItem", TOKEN_KEY);
            await jsRuntime.InvokeVoidAsync("localStorage.removeItem", EXPIRACION_KEY);
        }
    }
}

using System.Net.Http.Json;
using RecetArreWeb.DTOs;

namespace RecetArreWeb.Services
{
    /// <summary>
    /// Orquesta las operaciones de autenticación contra la API:
    /// login, registro, renovación del JWT y logout. Tras un login o
    /// registro exitoso persiste el token usando <see cref="ITokenService"/>.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>Autentica al usuario y guarda el token recibido.</summary>
        Task<RespuestaAutenticacion?> Login(CredencialesUsuario credenciales);

        /// <summary>Crea una cuenta nueva y deja al usuario logueado.</summary>
        Task<RespuestaAutenticacion?> Registrar(CredencialesUsuario credenciales);

        /// <summary>Pide un JWT nuevo al backend usando el token actual como credencial.</summary>
        Task<RespuestaAutenticacion?> RenovarToken();

        /// <summary>Cierra sesión borrando el token local.</summary>
        Task Logout();
    }

    /// <summary>Implementación HTTP del <see cref="IAuthService"/>.</summary>
    public class AuthService : IAuthService
    {
        private readonly HttpClient httpClient;
        private readonly ITokenService tokenService;
        private const string endpoint = "api/Cuentas";

        public AuthService(HttpClient httpClient, ITokenService tokenService)
        {
            this.httpClient = httpClient;
            this.tokenService = tokenService;
        }

        public async Task<RespuestaAutenticacion?> Login(CredencialesUsuario credenciales)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"{endpoint}/Login", credenciales);

                if (response.IsSuccessStatusCode)
                {
                    var respuesta = await response.Content.ReadFromJsonAsync<RespuestaAutenticacion>();
                    
                    if (respuesta != null)
                    {
                        await tokenService.GuardarToken(respuesta.Token, respuesta.Expiracion);
                        return respuesta;
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error en login: {error}");
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al hacer login: {ex.Message}");
                return null;
            }
        }

        public async Task<RespuestaAutenticacion?> Registrar(CredencialesUsuario credenciales)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"{endpoint}/registrar", credenciales);

                if (response.IsSuccessStatusCode)
                {
                    var respuesta = await response.Content.ReadFromJsonAsync<RespuestaAutenticacion>();
                    
                    if (respuesta != null)
                    {
                        await tokenService.GuardarToken(respuesta.Token, respuesta.Expiracion);
                        return respuesta;
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error en registro: {error}");
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar: {ex.Message}");
                return null;
            }
        }

        public async Task<RespuestaAutenticacion?> RenovarToken()
        {
            try
            {
                var token = await tokenService.ObtenerToken();

                if (string.IsNullOrEmpty(token))
                    return null;

                // En teoría el AuthorizationMessageHandler ya agrega el
                // header; acá se setea explícitamente como refuerzo por si
                // la renovación se dispara en escenarios donde el handler
                // no alcanzó a leer todavía el token.
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await httpClient.GetAsync($"{endpoint}/RenovarToken");

                if (response.IsSuccessStatusCode)
                {
                    var respuesta = await response.Content.ReadFromJsonAsync<RespuestaAutenticacion>();
                    
                    if (respuesta != null)
                    {
                        await tokenService.GuardarToken(respuesta.Token, respuesta.Expiracion);
                        return respuesta;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al renovar token: {ex.Message}");
                return null;
            }
        }

        public async Task Logout()
        {
            await tokenService.EliminarToken();
        }
    }
}

using System.Net.Http.Json;
using RecetArreWeb.DTOs;

namespace RecetArreWeb.Services
{
    /// <summary>
    /// Cliente HTTP para el módulo de medallas/logros (<c>api/Medallas</c>).
    ///
    /// La API expone dos caras del mismo recurso:
    ///  - <b>Catálogo público</b> (<see cref="ObtenerCatalogo"/>): lista
    ///    todas las medallas existentes, sin info de progreso ni usuario.
    ///    No requiere estar logueado; sirve para que cualquier visita
    ///    pueda ver qué se puede ganar.
    ///  - <b>Mis medallas</b> (<see cref="ObtenerMisMedallas"/>): lista
    ///    las medallas con el progreso del usuario autenticado
    ///    (desbloqueada sí/no, fecha, cuánto le falta). Requiere JWT.
    ///
    /// Además <see cref="EvaluarAhora"/> fuerza al backend a recalcular
    /// qué medallas corresponde desbloquear, por si hubo actividad
    /// reciente que todavía no se había procesado.
    /// </summary>
    public interface IMedallaService
    {
        /// <summary>Catálogo público (sin auth) de todas las medallas.</summary>
        Task<List<MedallaDto>> ObtenerCatalogo();

        /// <summary>Medallas del usuario autenticado, con progreso y estado.</summary>
        Task<List<MedallaConProgresoDto>> ObtenerMisMedallas();

        /// <summary>
        /// Dispara una evaluación inmediata en el backend. Devuelve las
        /// medallas que se acaban de desbloquear en esta llamada (o lista
        /// vacía si no hubo novedades).
        /// </summary>
        Task<List<MedallaDesbloqueadaDto>> EvaluarAhora();
    }

    public class MedallaService : IMedallaService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/Medallas";

        public MedallaService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<MedallaDto>> ObtenerCatalogo()
        {
            try
            {
                return await httpClient.GetFromJsonAsync<List<MedallaDto>>(endpoint)
                       ?? new List<MedallaDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener catálogo de medallas: {ex.Message}");
                return new List<MedallaDto>();
            }
        }

        public async Task<List<MedallaConProgresoDto>> ObtenerMisMedallas()
        {
            try
            {
                return await httpClient.GetFromJsonAsync<List<MedallaConProgresoDto>>($"{endpoint}/mis-medallas")
                       ?? new List<MedallaConProgresoDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener mis medallas: {ex.Message}");
                return new List<MedallaConProgresoDto>();
            }
        }

        public async Task<List<MedallaDesbloqueadaDto>> EvaluarAhora()
        {
            try
            {
                // POST sin body: el backend identifica al usuario por el
                // JWT del header y corre la lógica de evaluación.
                var response = await httpClient.PostAsync($"{endpoint}/evaluar", null);
                if (!response.IsSuccessStatusCode) return new List<MedallaDesbloqueadaDto>();
                return await response.Content.ReadFromJsonAsync<List<MedallaDesbloqueadaDto>>()
                       ?? new List<MedallaDesbloqueadaDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al evaluar medallas: {ex.Message}");
                return new List<MedallaDesbloqueadaDto>();
            }
        }
    }
}

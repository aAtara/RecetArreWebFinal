using System.Net.Http.Json;
using RecetArreWeb.DTOs;

namespace RecetArreWeb.Services
{
    /// <summary>
    /// Cliente HTTP para <c>api/Ratings</c>. Cubre las calificaciones
    /// (1-5 estrellas) que los usuarios dan a cada receta: listado por
    /// receta, promedio + distribución, mis ratings, crear/editar/borrar.
    /// </summary>
    public interface IRatingService
    {
        Task<List<RatingDto>> ObtenerPorReceta(int recetaId);
        Task<PromedioRatingDto?> ObtenerPromedio(int recetaId);
        Task<RatingDto?> Crear(RatingCreacionDto ratingDto);
        Task<bool> Actualizar(int id, RatingModificacionDto ratingDto);
        Task<bool> Eliminar(int id);
        Task<List<RatingDto>> ObtenerMisRatings();
    }

    public class RatingService : IRatingService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/Ratings";

        public RatingService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<RatingDto>> ObtenerPorReceta(int recetaId)
        {
            try
            {
                var ratings = await httpClient.GetFromJsonAsync<List<RatingDto>>($"{endpoint}/receta/{recetaId}");
                return ratings ?? new List<RatingDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener ratings: {ex.Message}");
                return new List<RatingDto>();
            }
        }

        public async Task<PromedioRatingDto?> ObtenerPromedio(int recetaId)
        {
            try
            {
                var promedio = await httpClient.GetFromJsonAsync<PromedioRatingDto>($"{endpoint}/receta/{recetaId}/promedio");
                return promedio;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener promedio de ratings: {ex.Message}");
                return null;
            }
        }

        public async Task<RatingDto?> Crear(RatingCreacionDto ratingDto)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync(endpoint, ratingDto);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<RatingDto>();
                }

                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al crear rating: {error}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear rating: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> Actualizar(int id, RatingModificacionDto ratingDto)
        {
            try
            {
                var response = await httpClient.PutAsJsonAsync($"{endpoint}/{id}", ratingDto);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar rating {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var response = await httpClient.DeleteAsync($"{endpoint}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar rating {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<List<RatingDto>> ObtenerMisRatings()
        {
            try
            {
                var ratings = await httpClient.GetFromJsonAsync<List<RatingDto>>($"{endpoint}/mis-ratings");
                return ratings ?? new List<RatingDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener mis ratings: {ex.Message}");
                return new List<RatingDto>();
            }
        }
    }
}
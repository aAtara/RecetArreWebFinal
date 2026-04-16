// DTOs de Categoría: objetos planos que viajan entre el front y la API.
// - CategoriaDto: lo que devuelve la API al listar/obtener.
// - CategoriaCreacionDto / CategoriaModificacionDto: payloads para POST/PUT.
namespace RecetArreWeb.DTOs
{
    /// <summary>Categoría tal como la devuelve la API (incluye Id y fecha).</summary>
    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string? Descripcion { get; set; }
        public DateTime CreadoUtc { get; set; }
    }

    /// <summary>Datos mínimos para crear una nueva categoría (POST).</summary>
    public class CategoriaCreacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Descripcion { get; set; }
    }

    /// <summary>Payload para modificar una categoría existente (PUT).</summary>
    public class CategoriaModificacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Descripcion { get; set; }
    }

   
}

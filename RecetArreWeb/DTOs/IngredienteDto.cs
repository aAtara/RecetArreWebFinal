// DTOs de Ingrediente (lectura, creación y modificación).
namespace RecetArreWeb.DTOs
{
    /// <summary>Ingrediente como lo devuelve la API.</summary>
    public class IngredienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
        public DateTime CreadoUtc { get; set; }
    }

    /// <summary>Payload para crear un ingrediente (POST).</summary>
    public class IngredienteCreacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
    }

    /// <summary>Payload para editar un ingrediente existente (PUT).</summary>
    public class IngredienteModificacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
    }
}
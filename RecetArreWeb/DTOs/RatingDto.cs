// DTOs de Rating (calificación 1-5 estrellas que un usuario da a una receta).
// Incluye también el DTO de promedio + distribución para la pantalla de detalle.

/// <summary>Rating persistido tal como lo devuelve la API.</summary>
public class RatingDto
{
    public int Id { get; set; }
    public int Valor { get; set; }
    public DateTime CreadoUtc { get; set; }
    public DateTime? ActualizadoUtc { get; set; }
    public int RecetaId { get; set; }
    public string UsuarioId { get; set; } = default!;
    public int? ComentarioId { get; set; }
}

/// <summary>Payload para calificar una receta (opcionalmente ligado a un comentario).</summary>
public class RatingCreacionDto
{
    public int Valor { get; set; }
    public int RecetaId { get; set; }
    public int? ComentarioId { get; set; }
}

/// <summary>Payload para cambiar el valor (1-5) de un rating ya existente.</summary>
public class RatingModificacionDto
{
    public int Valor { get; set; }
}

/// <summary>
/// Resumen estadístico de las calificaciones de una receta: promedio,
/// total de ratings y distribución por cantidad de estrellas.
/// Lo usa la pantalla de detalle para el gráfico de barras.
/// </summary>
public class PromedioRatingDto
{
    public int RecetaId { get; set; }
    public double Promedio { get; set; }
    public int TotalRatings { get; set; }
    public List<DistribucionDto>? Distribucion { get; set; }
    public string? Mensaje { get; set; }
}

/// <summary>Cantidad de ratings con un determinado valor de estrellas (1 a 5).</summary>
public class DistribucionDto
{
    public int Estrellas { get; set; }
    public int Cantidad { get; set; }
}
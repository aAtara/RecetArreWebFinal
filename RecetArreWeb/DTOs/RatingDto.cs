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

public class RatingCreacionDto
{
    public int Valor { get; set; }
    public int RecetaId { get; set; }
    public int? ComentarioId { get; set; }
}

public class RatingModificacionDto
{
    public int Valor { get; set; }
}

public class PromedioRatingDto
{
    public int RecetaId { get; set; }
    public double Promedio { get; set; }
    public int TotalRatings { get; set; }
    public List<DistribucionDto>? Distribucion { get; set; }
    public string? Mensaje { get; set; }
}

public class DistribucionDto
{
    public int Estrellas { get; set; }
    public int Cantidad { get; set; }
}
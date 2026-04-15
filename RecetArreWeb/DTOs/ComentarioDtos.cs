using System;
using System.ComponentModel.DataAnnotations;

namespace RecetArreWeb.DTOs
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public string Contenido { get; set; } = default!;
        public DateTime CreadoUtc { get; set; }
        public int RecetaId { get; set; }
        public string UsuarioId { get; set; } = default!;

        // Nuevas propiedades para integración con Rating
        public bool TieneRating { get; set; }
        public int RatingValor { get; set; }
    }

    public class ComentarioCreacionDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Contenido { get; set; } = default!;

        [Required]
        public int RecetaId { get; set; }

        // Opcional: Rating al crear comentario
        public int? Rating { get; set; }
    }

    public class ComentarioModificacionDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Contenido { get; set; } = default!;
    }
}
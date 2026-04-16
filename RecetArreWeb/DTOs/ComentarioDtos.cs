using System;
using System.ComponentModel.DataAnnotations;

// DTOs de Comentario. Los comentarios pueden llevar un rating asociado
// al momento de crearse (relación 1-1 opcional con un Rating).
namespace RecetArreWeb.DTOs
{
    /// <summary>Comentario tal como lo devuelve la API, con info de rating opcional.</summary>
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

    /// <summary>Payload para crear un comentario. Permite adjuntar un rating opcional.</summary>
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

    /// <summary>Payload para editar el contenido de un comentario existente.</summary>
    public class ComentarioModificacionDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Contenido { get; set; } = default!;
    }
}
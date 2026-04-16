// DTOs de Medallas. Hay tres variantes según qué tanto contexto
// necesita el consumidor:
//   - MedallaDto: definición estática del catálogo.
//   - MedallaConProgresoDto: lo anterior + estado/progreso del usuario.
//   - MedallaDesbloqueadaDto: versión mínima para notificar desbloqueos.
namespace RecetArreWeb.DTOs
{
    /// <summary>
    /// Medalla del catálogo (sin info de usuario). Condicion + Umbral
    /// definen la regla ("hacer X veces Y"); Tier/Color/Icono son visuales.
    /// </summary>
    public class MedallaDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = string.Empty;
        public string Color { get; set; } = "#cd7f32";
        public string Tier { get; set; } = "Bronce";
        public int Condicion { get; set; }
        public int Umbral { get; set; }
        public int Orden { get; set; }
    }

    /// <summary>
    /// Medalla + estado del usuario autenticado: si ya la desbloqueó,
    /// cuándo, y en qué valor va el progreso actual (para la barra).
    /// </summary>
    public class MedallaConProgresoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = string.Empty;
        public string Color { get; set; } = "#cd7f32";
        public string Tier { get; set; } = "Bronce";
        public int Condicion { get; set; }
        public int Umbral { get; set; }
        public int Orden { get; set; }
        public bool Desbloqueada { get; set; }
        public DateTime? DesbloqueadaUtc { get; set; }
        public int ProgresoActual { get; set; }
    }

    /// <summary>
    /// Versión compacta que devuelve <c>POST /evaluar</c>: solo las
    /// medallas que se acaban de ganar en esa evaluación.
    /// </summary>
    public class MedallaDesbloqueadaDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = string.Empty;
        public string Color { get; set; } = "#cd7f32";
        public string Tier { get; set; } = "Bronce";
    }
}

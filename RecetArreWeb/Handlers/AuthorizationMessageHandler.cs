using System.Net.Http.Headers;
using RecetArreWeb.Services;

namespace RecetArreWeb.Handlers
{
    /// <summary>
    /// Handler HTTP que intercepta TODAS las requests salientes del
    /// HttpClient global y les agrega el header
    /// <c>Authorization: Bearer &lt;jwt&gt;</c> si hay un token guardado.
    ///
    /// Se registra en <c>Program.cs</c> envolviendo al HttpClientHandler
    /// estándar, así cada servicio (CategoriaService, RecetaService,
    /// etc.) puede hacer sus llamadas sin preocuparse por adjuntar el
    /// token manualmente.
    /// </summary>
    public class AuthorizationMessageHandler : DelegatingHandler
    {
        private readonly ITokenService tokenService;

        public AuthorizationMessageHandler(ITokenService tokenService)
        {
            this.tokenService = tokenService;
        }

        /// <summary>
        /// Se ejecuta antes de enviar cada request HTTP. Si hay token
        /// válido lo agrega como Bearer; si no, deja pasar la request
        /// tal cual (endpoints públicos siguen funcionando).
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // ObtenerToken devuelve null si el token expiró (y lo limpia),
            // así que en ese caso mandamos la request sin Authorization.
            var token = await tokenService.ObtenerToken();

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // Delegamos al siguiente handler de la cadena (HttpClientHandler).
            return await base.SendAsync(request, cancellationToken);
        }
    }
}

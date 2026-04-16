using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using RecetArreWeb.Services;

namespace RecetArreWeb.Auth
{
    /// <summary>
    /// Proveedor del estado de autenticación para Blazor. Es la pieza que
    /// conecta el JWT persistido en localStorage con el sistema de
    /// <c>[Authorize]</c> y <c>&lt;AuthorizeView&gt;</c> de Blazor.
    ///
    /// Flujo general:
    ///  - Al iniciar la app, Blazor llama a <see cref="GetAuthenticationStateAsync"/>
    ///    para saber si hay usuario logueado. Leemos el token, lo parseamos
    ///    y devolvemos un ClaimsPrincipal con los claims del JWT.
    ///  - Cuando el usuario hace login/logout, las páginas llaman a
    ///    <see cref="NotificarLogin"/> o <see cref="NotificarLogout"/>
    ///    para que Blazor re-renderice la UI dependiente de auth.
    /// </summary>
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly ITokenService tokenService;

        // Estado "anónimo" reutilizable: ClaimsPrincipal vacío sin identidad
        // autenticada. Se devuelve cuando no hay token válido.
        private readonly AuthenticationState anonimo = new(new ClaimsPrincipal(new ClaimsIdentity()));

        public AuthStateProvider(ITokenService tokenService)
        {
            this.tokenService = tokenService;
        }

        /// <summary>
        /// Método que Blazor invoca para conocer el estado de auth actual.
        /// Si no hay token (o está expirado) devuelve el estado anónimo;
        /// si hay, arma el principal a partir de los claims del JWT.
        /// </summary>
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // ObtenerToken ya descarta tokens expirados, así que acá
            // alcanza con chequear null/vacío.
            var token = await tokenService.ObtenerToken();

            if (string.IsNullOrEmpty(token))
                return anonimo;

            return ConstruirAuthenticationState(token);
        }

        /// <summary>
        /// Decodifica un JWT y arma un <see cref="AuthenticationState"/>
        /// con los claims que contiene (sub, email, roles, etc.).
        /// No valida firma: el backend ya la valida en cada request;
        /// acá solo se leen los claims para mostrar info en la UI.
        /// </summary>
        public AuthenticationState ConstruirAuthenticationState(string token)
        {
            try
            {
                // JwtSecurityTokenHandler.ReadJwtToken solo parsea, no valida.
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                // Se usa "jwt" como authenticationType para marcar la identidad
                // como autenticada (cualquier string no vacío alcanza).
                var claims = jwtToken.Claims;
                var identity = new ClaimsIdentity(claims, "jwt");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch
            {
                // Si el token está corrupto, tratamos al usuario como anónimo.
                return anonimo;
            }
        }

        /// <summary>
        /// Notifica a Blazor que el usuario acaba de iniciar sesión con
        /// el <paramref name="token"/> recibido. Dispara el re-render de
        /// todos los <c>&lt;AuthorizeView&gt;</c> de la app.
        /// </summary>
        public void NotificarLogin(string token)
        {
            var authState = ConstruirAuthenticationState(token);
            NotifyAuthenticationStateChanged(Task.FromResult(authState));
        }

        /// <summary>
        /// Notifica a Blazor que el usuario cerró sesión y debe tratarse
        /// como anónimo de ahora en más.
        /// </summary>
        public void NotificarLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(anonimo));
        }
    }
}

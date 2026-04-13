using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace FlowersStore.API.Handlers
{
    public class JwtAuthenticationHandler : DelegatingHandler
    {
        private readonly string _jwtSecret;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;

        public JwtAuthenticationHandler()
        {
            // Читаем из Web.config / App.config
            _jwtSecret = System.Configuration.ConfigurationManager.AppSettings["Jwt:Secret"];
            _jwtIssuer = System.Configuration.ConfigurationManager.AppSettings["Jwt:Issuer"];
            _jwtAudience = System.Configuration.ConfigurationManager.AppSettings["Jwt:Audience"];
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Получаем токен из заголовка Authorization
            var token = GetTokenFromRequest(request);

            if (!string.IsNullOrEmpty(token))
            {
                var principal = AttachUserToContext(token);
                if (principal != null)
                {
                    // Устанавливаем Principal для текущего запроса
                    Thread.CurrentPrincipal = principal;
                    if (HttpContext.Current != null)
                    {
                        HttpContext.Current.User = principal;
                    }
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }

        private string GetTokenFromRequest(HttpRequestMessage request)
        {
            // Получаем заголовок Authorization
            var authHeader = request.Headers.Authorization;
            if (authHeader != null && authHeader.Scheme == "Bearer")
            {
                return authHeader.Parameter;
            }

            // Также можно получить из строки запроса
            var queryParams = request.GetQueryNameValuePairs();
            var tokenParam = queryParams.FirstOrDefault(q => q.Key == "token");
            if (!string.IsNullOrEmpty(tokenParam.Key))
            {
                return tokenParam.Value;
            }

            return null;
        }

        private ClaimsPrincipal AttachUserToContext(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSecret);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = _jwtAudience,
                    ClockSkew = TimeSpan.Zero,
                    ValidateLifetime = true
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;

                return principal;
            }
            catch (Exception)
            {
                // Не валидный токен - игнорируем
                return null;
            }
        }
    }
}
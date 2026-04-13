using BCrypt.Net; 
using FlowersStore.API.Models;
using FlowersStore.Application.DTOs;
using FlowersStore.Application.Services;
using FlowersStore.Domain.Entities;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/auth")] 
    public class AuthController : ApiController 
    {
        private readonly IUserRepository _userRepository;
        private readonly string _jwtSecret;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;

        public AuthController()
        {
            var context = new AppDbContext();
            _userRepository = new UserRepository(context);

            _jwtSecret = System.Configuration.ConfigurationManager.AppSettings["Jwt:Secret"];
            _jwtIssuer = System.Configuration.ConfigurationManager.AppSettings["Jwt:Issuer"];
            _jwtAudience = System.Configuration.ConfigurationManager.AppSettings["Jwt:Audience"];
        }

        /// Вход в систему
        [HttpPost]
        [Route("login")]
        public async Task<IHttpActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = _userRepository.GetByUsername(request.Username);

                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                    return Unauthorized(); 

                if (!user.IsActive)
                    return Content(HttpStatusCode.Unauthorized, ApiResponse<object>.Error("Пользователь заблокирован"));

                var token = GenerateJwtToken(user);

                return Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse
                {
                    Token = token,
                    UserId = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role.ToString(),
                    ExpiresAt = DateTime.Now.AddHours(24)
                }));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Регистрация нового пользователя (только для администратора)
        [HttpPost]
        [Route("register")]
        [Authorize(Roles = "Администратор")]
        public async Task<IHttpActionResult> Register([FromBody] RegisterDto request)
        {
            try
            {
                var authService = new AuthService();
                var result = authService.Register(request);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Пользователь успешно зарегистрирован"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка регистрации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Смена пароля
        [HttpPost]
        [Route("change-password")]
        [Authorize]
        public async Task<IHttpActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            try
            {
                var principal = RequestContext.Principal as ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null)
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Не удалось определить пользователя"));

                var userId = int.Parse(userIdClaim.Value);
                var authService = new AuthService();
                var result = authService.ChangePassword(request, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Пароль успешно изменен"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка смены пароля"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _jwtIssuer,
                Audience = _jwtAudience
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
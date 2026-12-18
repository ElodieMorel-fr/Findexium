using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [AllowAnonymous]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly ILogger<LoginController> _logger;
        public LoginController(ILoginService loginService, ILogger<LoginController> logger)
        {
            _loginService = loginService;
            _logger = logger;
        }

        [HttpPost]        
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            string? token = await _loginService.LoginAsync(loginModel);
            if (token == null)
            {
                string error = "Identifiant ou mot de passe incorrect.";
                _logger.LogWarning("Authentification de l'utilisateur '{UserName}' : '{Error}'",loginModel.UserName, error);                
                return Unauthorized(error);
            }

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);            
            _logger.LogInformation("Authentification de l'utilisateur {NameIdentifier} réussie", jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
            return Ok(new { token });
        }            
    }
}
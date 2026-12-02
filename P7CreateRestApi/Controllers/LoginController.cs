using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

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

            _logger.LogInformation("Authentification de l'utilisateur '{UserName}' réussie", loginModel.UserName);
            return Ok(new { token });
        }            
    }
}
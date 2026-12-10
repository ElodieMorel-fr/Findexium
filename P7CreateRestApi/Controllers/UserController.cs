using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Constants;
using P7CreateRestApi.Exceptions;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = Roles.Admin)]
    public class UserController : ControllerBase
    {        
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {     
            _userService = userService;
            _logger = logger;
        }
        

        [HttpPost]        
        public async Task<IActionResult> AddUser([FromBody] UserRequest userRequest)
        {
            try
            {
                UserResponse newUser = await _userService.CreateAsync(userRequest);
                _logger.LogInformation("User {UserId} ajouté par l'utilisateur '{UserName}'", newUser.Id, User.Identity?.Name);
                return Ok(newUser);
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning("'{UserName}' n'a pu créer un User : {Error}", User.Identity?.Name, ex.Message);
                return BadRequest(ex.Message);
            }            
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            UserResponse? user = await _userService.FindByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User {UserId} introuvable, récupération impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"User {id} introuvable");
            }

            _logger.LogInformation("User {UserId} récupéré par l'utilisateur '{UserName}'", user.Id, User.Identity?.Name);
            return Ok(user);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserRequest userRequest)
        {
            try
            {
                UserResponse? user = await _userService.UpdateAsync(id, userRequest);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} introuvable, modification impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                    return NotFound($"User {id} introuvable");
                }

                _logger.LogInformation("User {UserId} modifié par l'utilisateur '{UserName}'", user.Id, User.Identity?.Name);
                return Ok(user);
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning("'{UserName}' n'a pu modifier le User {UserId}: {Error}", User.Identity?.Name, id, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!await _userService.DeleteAsync(id))
            {
                _logger.LogWarning("User {UserId} introuvable, suppression impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"User {id} introuvable");
            }

            _logger.LogInformation("User {UserId} supprimé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
            return Ok();

        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            List<UserResponse> userResponses = await _userService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur '{UserName}' : {Count} User(s)", User.Identity?.Name, userResponses.Count);
            return Ok(userResponses);
        }

    }
}
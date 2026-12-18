using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;
using System.Security.Claims;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly ILogger<RatingController> _logger;

        public RatingController(IRatingService ratingService, ILogger<RatingController> logger)
        {
            _ratingService = ratingService;
            _logger = logger;
        }

       
        [HttpPost]        
        public async Task<IActionResult> AddRating([FromBody] RatingRequest ratingRequest)
        {
            RatingResponse newRating = await _ratingService.CreateAsync(ratingRequest);
            _logger.LogInformation("Rating {RatingId} ajouté par l'utilisateur {NameIdentifier}", newRating.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(newRating);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetRatingById(int id)
        {
            RatingResponse? rating = await _ratingService.FindByIdAsync(id);
            if (rating == null)
            {
                _logger.LogWarning("Rating {RatingId} introuvable, récupération impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"Rating {id} introuvable");
            }

            _logger.LogInformation("Rating {RatingId} récupéré par l'utilisateur {NameIdentifier}", rating.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(rating);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateRating(int id, [FromBody] RatingRequest ratingRequest)
        {         
            RatingResponse? rating = await _ratingService.UpdateAsync(id, ratingRequest);
            if (rating == null)
            {
                _logger.LogWarning("Rating {RatingId} introuvable, modification impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"Rating {id} introuvable");
            }

            _logger.LogInformation("Rating {RatingId} modifié par l'utilisateur {NameIdentifier}", rating.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(rating);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteRating(int id)
        {            
            if (!await _ratingService.DeleteAsync(id))
            {
                _logger.LogWarning("Rating {RatingId} introuvable, suppression impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"Rating {id} introuvable");
            }

            _logger.LogInformation("Rating {RatingId} supprimé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRatings()
        {
            List<RatingResponse> ratingResponses = await _ratingService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur {NameIdentifier} : {Count} Rating(s)", User.FindFirstValue(ClaimTypes.NameIdentifier), ratingResponses.Count);
            return Ok(ratingResponses);
        }
    }
}
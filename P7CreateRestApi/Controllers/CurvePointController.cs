using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CurvePointController : ControllerBase
    {
        private readonly ICurvePointService _curvePointService;
        private readonly ILogger<CurvePointController> _logger;

        public CurvePointController(ICurvePointService curvePointService, ILogger<CurvePointController> logger)
        {
            _curvePointService = curvePointService;
            _logger = logger;
        }
       
        [HttpPost]        
        public async Task<IActionResult> AddCurvePoint([FromBody] CurvePointRequest curvePointRequest)
        {
            CurvePointResponse newCurvePoint = await _curvePointService.CreateAsync(curvePointRequest);
            _logger.LogInformation("CurvePoint {CurvePointId} ajouté par l'utilisateur '{UserName}'", newCurvePoint.Id, User.Identity?.Name);
            return Ok(newCurvePoint);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCurvePointById(int id)
        {
            CurvePointResponse? curvePoint = await _curvePointService.FindByIdAsync(id);
            if (curvePoint == null)
            {
                _logger.LogWarning("CurvePoint {CurvePointId} introuvable, récupération impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"CurvePoint {id} introuvable");
            }

            _logger.LogInformation("CurvePoint {CurvePointId} récupéré par l'utilisateur '{UserName}'", curvePoint.Id, User.Identity?.Name);
            return Ok(curvePoint);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateCurvePoint(int id, [FromBody] CurvePointRequest curvePointRequest)
        {            
            CurvePointResponse? curvePoint = await _curvePointService.UpdateAsync(id, curvePointRequest);
            if (curvePoint == null)
            {
                _logger.LogWarning("CurvePoint {CurvePointId} introuvable, modification impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"CurvePoint {id} introuvable");
            }

            _logger.LogInformation("CurvePoint {CurvePointId} modifié par l'utilisateur '{UserName}'", curvePoint.Id, User.Identity?.Name);
            return Ok(curvePoint);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCurvePoint(int id)
        {
            if (!await _curvePointService.DeleteAsync(id))
            {
                _logger.LogWarning("CurvePoint {CurvePointId} introuvable, suppression impossible, demandé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"CurvePoint {id} introuvable");
            }

            _logger.LogInformation("CurvePoint {CurvePointId} supprimé par l'utilisateur '{UserName}'", id, User.Identity?.Name);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCurvePoints()
        {
            List<CurvePointResponse> curvePointResponses = await _curvePointService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur '{UserName}' : {Count} CurvePoint(s)", User.Identity?.Name, curvePointResponses.Count);
            return Ok(curvePointResponses);
        }
    }
}
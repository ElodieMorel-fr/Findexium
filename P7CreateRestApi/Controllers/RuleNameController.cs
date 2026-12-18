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
    public class RuleNameController : ControllerBase
    {
        private readonly IRuleNameService _ruleNameService;
        private readonly ILogger<RuleNameController> _logger;

        public RuleNameController(IRuleNameService ruleNameService, ILogger<RuleNameController> logger)
        {
            _ruleNameService = ruleNameService;
            _logger = logger;
        }

        [HttpPost]        
        public async Task<IActionResult> AddRuleName([FromBody] RuleNameRequest ruleNameRequest)
        {
            RuleNameResponse newRuleName = await _ruleNameService.CreateAsync(ruleNameRequest);
            _logger.LogInformation("RuleName {RuleNameId} ajouté par l'utilisateur {NameIdentifier}", newRuleName.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(newRuleName);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetRuleNameById(int id)
        {
            RuleNameResponse? ruleName = await _ruleNameService.FindByIdAsync(id);
            if (ruleName == null)
            {
                _logger.LogWarning("RuleName {RuleNameId} introuvable, récupération impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"RuleName {id} introuvable");
            }

            _logger.LogInformation("RuleName {RuleNameId} récupéré par l'utilisateur {NameIdentifier}", ruleName.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(ruleName);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateRuleName(int id, [FromBody] RuleNameRequest ruleNameRequest)
        {
            RuleNameResponse? ruleName = await _ruleNameService.UpdateAsync(id, ruleNameRequest);
            if (ruleName == null)
            {
                _logger.LogWarning("RuleName {RuleNameId} introuvable, modification impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"RuleName {id} introuvable");
            }

            _logger.LogInformation("RuleName {RuleNameId} modifié par l'utilisateur {NameIdentifier}", ruleName.Id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(ruleName);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteRuleName(int id)
        {
            if (!await _ruleNameService.DeleteAsync(id))
            {
                _logger.LogWarning("RuleName {RuleNameId} introuvable, suppression impossible, demandé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"RuleName {id} introuvable");
            }

            _logger.LogInformation("RuleName {RuleNameId} supprimé par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRuleNames()
        {
            List<RuleNameResponse> ruleNameResponses = await _ruleNameService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur {NameIdentifier} : {Count} RuleName(s)", User.FindFirstValue(ClaimTypes.NameIdentifier), ruleNameResponses.Count);
            return Ok(ruleNameResponses);
        }
    }
}
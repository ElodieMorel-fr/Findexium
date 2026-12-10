using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TradeController : ControllerBase
    {
        private readonly ITradeService _tradeService;
        private readonly ILogger<TradeController> _logger;

        public TradeController(ITradeService tradeService, ILogger<TradeController> logger)
        {
            _tradeService = tradeService;
            _logger = logger;
        }
        
        [HttpPost]        
        public async Task<IActionResult> AddTrade([FromBody] TradeRequest tradeRequest)
        {
            TradeResponse newTrade = await _tradeService.CreateAsync(tradeRequest);
            _logger.LogInformation("Trade {TradeId} ajoutée par l'utilisateur '{UserName}'", newTrade.TradeId, User.Identity?.Name);
            return Ok(newTrade);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetTradeById(int id)
        {
            TradeResponse? trade = await _tradeService.FindByIdAsync(id);
            if (trade == null)
            {
                _logger.LogWarning("Trade {TradeId} introuvable, récupération impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"Trade {id} introuvable");
            }

            _logger.LogInformation("Trade {TradeId} récupérée par l'utilisateur '{UserName}'", trade.TradeId, User.Identity?.Name);
            return Ok(trade);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateTrade(int id, [FromBody] TradeRequest tradeRequest)
        {            
            TradeResponse? trade = await _tradeService.UpdateAsync(id, tradeRequest);
            if (trade == null)
            {
                _logger.LogWarning("Trade {TradeId} introuvable, modification impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"Trade {id} introuvable");
            }

            _logger.LogInformation("Trade {TradeId} modifiée par l'utilisateur '{UserName}'", trade.TradeId, User.Identity?.Name);
            return Ok(trade);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteTrade(int id)
        {
            if (!await _tradeService.DeleteAsync(id))
            {
                _logger.LogWarning("Trade {TradeId} introuvable, suppression impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"Trade {id} introuvable");
            }

            _logger.LogInformation("Trade {TradeId} supprimée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTrades()
        {
            List<TradeResponse> tradeResponses = await _tradeService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur '{UserName}' : {Count} Trade(s)", User.Identity?.Name, tradeResponses.Count);
            return Ok(tradeResponses);
        }
    }
}
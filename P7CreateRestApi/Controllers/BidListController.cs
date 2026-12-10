using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class BidListController : ControllerBase
    {
        private readonly IBidListService _bidListService;
        private readonly ILogger<BidListController> _logger;
        public BidListController(IBidListService bidListService, ILogger<BidListController> logger)
        {
            _bidListService = bidListService;
            _logger = logger;
        }        
       
        [HttpPost]        
        public async Task<IActionResult> AddBid([FromBody] BidListRequest bidListRequest)
        {            
            BidListResponse newBid = await _bidListService.CreateAsync(bidListRequest);
            _logger.LogInformation("BidList {BidListId} ajoutée par l'utilisateur '{UserName}'", newBid.BidListId, User.Identity?.Name);
            return Ok(newBid);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBidById(int id)
        {
            BidListResponse? bid = await _bidListService.FindByIdAsync(id);
            if (bid == null)
            {
                _logger.LogWarning("BidList {BidListId} introuvable, récupération impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"BidList {id} introuvable");
            }
           
            _logger.LogInformation("BidList {BidListId} récupérée par l'utilisateur '{UserName}'", bid.BidListId, User.Identity?.Name);            
            return Ok(bid);           
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBid(int id, [FromBody] BidListRequest bidListRequest)
        {            
            BidListResponse? bid = await _bidListService.UpdateAsync(id, bidListRequest);
            if (bid == null)
            {
                _logger.LogWarning("BidList {BidListId} introuvable, modification impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"BidList {id} introuvable");
            }
            _logger.LogInformation("BidList {BidListId} modifiée par l'utilisateur '{UserName}'", bid.BidListId, User.Identity?.Name);
            return Ok(bid);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBid(int id)
        {
            if(!await _bidListService.DeleteAsync(id))
            {
                _logger.LogWarning("BidList {BidListId} introuvable, suppression impossible, demandée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
                return NotFound($"BidList {id} introuvable");
            }

            _logger.LogInformation("BidList {BidListId} supprimée par l'utilisateur '{UserName}'", id, User.Identity?.Name);
            return Ok();
        }

        [HttpGet]        
        public async Task<IActionResult> GetAllBids()
        {
            List<BidListResponse> bidListResponses = await _bidListService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur '{UserName}' : {Count} BidList(s)", User.Identity?.Name, bidListResponses.Count);
            return Ok(bidListResponses);            
        }
    }
}
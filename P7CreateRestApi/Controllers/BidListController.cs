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
            _logger.LogInformation("BidList {BidListId} ajoutée par l'utilisateur {NameIdentifier}", newBid.BidListId, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(newBid);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBidById(int id)
        {
            BidListResponse? bid = await _bidListService.FindByIdAsync(id);
            if (bid == null)
            {
                _logger.LogWarning("BidList {BidListId} introuvable, récupération impossible, demandée par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"BidList {id} introuvable");
            }
           
            _logger.LogInformation("BidList {BidListId} récupérée par l'utilisateur {NameIdentifier}", bid.BidListId, User.FindFirstValue(ClaimTypes.NameIdentifier));            
            return Ok(bid);           
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBid(int id, [FromBody] BidListRequest bidListRequest)
        {            
            BidListResponse? bid = await _bidListService.UpdateAsync(id, bidListRequest);
            if (bid == null)
            {
                _logger.LogWarning("BidList {BidListId} introuvable, modification impossible, demandée par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"BidList {id} introuvable");
            }
            _logger.LogInformation("BidList {BidListId} modifiée par l'utilisateur {NameIdentifier}", bid.BidListId, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(bid);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBid(int id)
        {
            if(!await _bidListService.DeleteAsync(id))
            {
                _logger.LogWarning("BidList {BidListId} introuvable, suppression impossible, demandée par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
                return NotFound($"BidList {id} introuvable");
            }

            _logger.LogInformation("BidList {BidListId} supprimée par l'utilisateur {NameIdentifier}", id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok();
        }

        [HttpGet]        
        public async Task<IActionResult> GetAllBids()
        {
            List<BidListResponse> bidListResponses = await _bidListService.GetAllAsync();
            _logger.LogInformation("Liste récupérée par l'utilisateur {NameIdentifier} : {Count} BidList(s)", User.FindFirstValue(ClaimTypes.NameIdentifier), bidListResponses.Count);
            return Ok(bidListResponses);            
        }
    }
}
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class BidListService : IBidListService
    {
        private readonly IBidListRepository _bidListRepository;
        private readonly ICurrentUserService _currentUserService;

        public BidListService(IBidListRepository bidListRepository, ICurrentUserService currentUserService)
        {
            _bidListRepository = bidListRepository;
            _currentUserService = currentUserService;
        }

        public async Task<BidListResponse> CreateAsync(BidListRequest bidListRequest)
        {
            BidList bidList = MapToEntity(bidListRequest);
            bidList.CreationName = _currentUserService.UserName;
            bidList.CreationDate = DateTime.Now;
           
            await _bidListRepository.AddAsync(bidList);
            return MapToResponse(bidList);            
        }

        public async Task<BidListResponse?> FindByIdAsync(int id)
        {
            BidList? bidList = await _bidListRepository.FindByIdAsync(id);
            return bidList == null ? null : MapToResponse(bidList);
            

        }

        public async Task<BidListResponse?> UpdateAsync(int id, BidListRequest bidListRequest)
        {            
            BidList? existingBidList = await _bidListRepository.FindByIdAsync(id);
            if (existingBidList == null)
                return null;
            
            MapToEntity(bidListRequest, existingBidList);
            existingBidList.RevisionName = _currentUserService.UserName;
            existingBidList.RevisionDate = DateTime.Now;
            await _bidListRepository.UpdateAsync(existingBidList);

            return MapToResponse(existingBidList);

        }

        public async Task<bool> DeleteAsync(int id)
        {
            BidList? bidList = await _bidListRepository.FindByIdAsync(id);
            if (bidList == null)
                return false;

            await _bidListRepository.DeleteAsync(bidList);
            return true;

        }

        public async Task<List<BidListResponse>> GetAllAsync() 
        {
            var response = new List<BidListResponse>();
            foreach (var bidList in await _bidListRepository.GetAllAsync())
            {
                response.Add(MapToResponse(bidList));
            }
            return response;
        }

        private static BidList MapToEntity(BidListRequest bidListRequest, BidList? bidList = null)
        {
            if (bidList == null)
                bidList = new BidList();
                        
            bidList.Account = bidListRequest.Account;
            bidList.BidType = bidListRequest.BidType;
            bidList.BidQuantity = bidListRequest.BidQuantity;
            bidList.AskQuantity = bidListRequest.AskQuantity;
            bidList.Bid = bidListRequest.Bid;
            bidList.Ask = bidListRequest.Ask;
            bidList.Benchmark = bidListRequest.Benchmark;
            bidList.BidListDate = bidListRequest.BidListDate;
            bidList.Commentary = bidListRequest.Commentary;
            bidList.BidSecurity = bidListRequest.BidSecurity;
            bidList.BidStatus = bidListRequest.BidStatus;
            bidList.Trader = bidListRequest.Trader;
            bidList.Book = bidListRequest.Book;
            bidList.DealName = bidListRequest.DealName;
            bidList.DealType = bidListRequest.DealType;
            bidList.SourceListId = bidListRequest.SourceListId;
            bidList.Side = bidListRequest.Side;

            return bidList;
            
        }
      
        private static BidListResponse MapToResponse(BidList bidList)
        {
            return new BidListResponse()
            {
                BidListId = bidList.BidListId,
                Account = bidList.Account,
                BidType = bidList.BidType,
                BidQuantity = bidList.BidQuantity,
                AskQuantity = bidList.AskQuantity,
                Bid = bidList.Bid,
                Ask = bidList.Ask,
                Benchmark = bidList.Benchmark,
                BidListDate = bidList.BidListDate,
                Commentary = bidList.Commentary,
                BidSecurity = bidList.BidSecurity,
                BidStatus = bidList.BidStatus,
                Trader = bidList.Trader,
                Book = bidList.Book,
                CreationName = bidList.CreationName,
                CreationDate = bidList.CreationDate,
                RevisionName = bidList.RevisionName,
                RevisionDate = bidList.RevisionDate,
                DealName = bidList.DealName,
                DealType = bidList.DealType,
                SourceListId = bidList.SourceListId,
                Side = bidList.Side
            };
        }
    }
}

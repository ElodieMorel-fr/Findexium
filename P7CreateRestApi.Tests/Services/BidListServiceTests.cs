using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests.Services
{
    public class BidListServiceTests
    {
        const string currentUserName = "TU_Utilisateur";

        [Fact]
        public async Task CreateAsync_ReturnBidListResponse_WhenInputIsValid()
        {
            //Arrange            
            BidListRequest bidListRequest = new BidListRequest { Account = "CompteTest", BidType = "TypeTest", BidQuantity = 2 };
            var bidListRepo = new Mock<IBidListRepository>();
            var currentUserService = new Mock<ICurrentUserService>();
            currentUserService.Setup(c => c.UserName).Returns(currentUserName);
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);
            DateTime beforeAct = DateTime.Now;

            //Act
            BidListResponse response = await service.CreateAsync(bidListRequest);

            //Assert
            Assert.Equal(bidListRequest.Account, response.Account);
            Assert.Equal(bidListRequest.BidType, response.BidType);
            Assert.Equal(bidListRequest.BidQuantity, response.BidQuantity);
            Assert.Equal(currentUserName, response.CreationName);
            Assert.NotNull(response.CreationDate);
            Assert.InRange(response.CreationDate!.Value, beforeAct, DateTime.Now);
            bidListRepo.Verify(repo => repo.AddAsync(It.Is<BidList>(b => b.Account == bidListRequest.Account 
                                                        && b.BidType == bidListRequest.BidType
                                                        && b.BidQuantity == bidListRequest.BidQuantity
                                                        && b.CreationName == currentUserName
                                                        && b.CreationDate != null)), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            int idToFind = 10;
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync((BidList?)null);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);

            //Act
            BidListResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.Null(response);
            bidListRepo.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnBidListResponse_WhenIdExists()
        {
            //Arrange
            BidList existingBidList = GetBidList();
            int idToFind = existingBidList.BidListId;
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync(existingBidList);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);

            //Act
            BidListResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingBidList.BidListId, response!.BidListId);
            Assert.Equal(existingBidList.Account, response.Account);
            Assert.Equal(existingBidList.BidType, response.BidType);
            Assert.Equal(existingBidList.BidQuantity, response.BidQuantity);
            Assert.Equal(existingBidList.AskQuantity, response.AskQuantity);
            Assert.Equal(existingBidList.CreationName, response.CreationName);
            Assert.Equal(existingBidList.CreationDate, response.CreationDate);
            Assert.Equal(existingBidList.RevisionName, response.RevisionName);
            Assert.Equal(existingBidList.RevisionDate, response.RevisionDate);            
            bidListRepo.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnBidListResponse_WhenIdExists()
        {
            //Arrange            
            BidList existingBidList = GetBidList();
            BidListRequest bidListRequest = new BidListRequest { Account = "CompteTest", BidType = "TypeTest", BidQuantity = 2};
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(existingBidList.BidListId)).ReturnsAsync(existingBidList);
            var currentUserService = new Mock<ICurrentUserService>();
            currentUserService.Setup(c => c.UserName).Returns(currentUserName);
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);
            DateTime beforeAct = DateTime.Now;

            //Act
            BidListResponse? response = await service.UpdateAsync(existingBidList.BidListId, bidListRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(bidListRequest.Account, response!.Account);
            Assert.Equal(bidListRequest.BidType, response.BidType);
            Assert.Equal(bidListRequest.BidQuantity, response.BidQuantity);
            Assert.Equal("User1", response.CreationName);
            Assert.Equal(new DateTime(2026, 12, 8), response.CreationDate);
            Assert.Equal(currentUserName, response.RevisionName);
            Assert.NotNull(response.RevisionDate);
            Assert.InRange(response.RevisionDate!.Value, beforeAct, DateTime.Now);            
            bidListRepo.Verify(repo => repo.UpdateAsync(It.Is<BidList>(b => b.BidListId == existingBidList.BidListId
                                            && b.Account == bidListRequest.Account
                                            && b.BidType == bidListRequest.BidType
                                            && b.BidQuantity == bidListRequest.BidQuantity
                                            && b.RevisionName == currentUserName
                                            && b.RevisionDate != null)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            BidListRequest bidListRequest = new BidListRequest { Account = "CompteTest", BidType = "TypeTest", BidQuantity = 2 };
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(1)).ReturnsAsync((BidList?) null);
            var currentUserService = new Mock<ICurrentUserService>();            
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);            

            //Act
            BidListResponse? response = await service.UpdateAsync(1, bidListRequest);

            //Assert
            Assert.Null(response);          
            bidListRepo.Verify(repo => repo.UpdateAsync(It.IsAny<BidList>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange            
            BidList existingBidList = GetBidList();
            int idToDelete = existingBidList.BidListId;
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync(existingBidList);
            var currentUserService = new Mock<ICurrentUserService>();            
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);            

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            bidListRepo.Verify(repo => repo.DeleteAsync(existingBidList), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync((BidList?) null);
            var currentUserService = new Mock<ICurrentUserService>();            
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            bidListRepo.Verify(repo => repo.DeleteAsync(It.IsAny<BidList>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoBidList()
        {
            //Arrange
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<BidList>());
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);

            //Act
            List<BidListResponse> response = await service.GetAllAsync();

            //Assert
            Assert.Empty(response);
            bidListRepo.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenBidListExists()
        {
            //Arrange
            BidList existingBidList = GetBidList();
            var bidListRepo = new Mock<IBidListRepository>();
            bidListRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<BidList>() { existingBidList });
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new BidListService(bidListRepo.Object, currentUserService.Object);

            //Act
            List<BidListResponse> response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);            
            Assert.Single(response);
            Assert.Equal(existingBidList.BidListId, response[0].BidListId);
            Assert.Equal(existingBidList.Account, response[0].Account);
            bidListRepo.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        private static BidList GetBidList()
        {
            return new BidList
            {
                BidListId = 1,
                Account = "Account1",
                BidType = "BidType1",
                BidQuantity = 10,
                AskQuantity = 8,
                CreationDate = new DateTime(2026, 12, 8),
                CreationName = "User1",
                RevisionDate = new DateTime(2026, 12, 9),
                RevisionName = "User2"
            };
        }
    }
}
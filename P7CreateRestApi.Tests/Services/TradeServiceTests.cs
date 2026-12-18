using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests.Services
{
    public class TradeServiceTests
    {
        const string currentUserName = "TU_Utilisateur";
        int count=0;

        [Fact]
        public async Task CreateAsync_ReturnTradeResponse_WhenInputIsValid()
        {
            //Arrange            
            TradeRequest tradeRequest = GetTradeRequest("New");
            var repository = new Mock<ITradeRepository>();
            var currentUserService = new Mock<ICurrentUserService>();
            currentUserService.Setup(c => c.UserName).Returns(currentUserName);
            var service = new TradeService(repository.Object, currentUserService.Object);
            DateTime beforeAct = DateTime.Now;

            //Act
            TradeResponse response = await service.CreateAsync(tradeRequest);

            //Assert           
            Assert.NotNull(response);
            Assert.Equal(tradeRequest.Account, response.Account);
            Assert.Equal(tradeRequest.AccountType, response.AccountType);
            Assert.Equal(tradeRequest.BuyQuantity, response.BuyQuantity);
            Assert.Equal(tradeRequest.SellQuantity, response.SellQuantity);
            Assert.Equal(tradeRequest.BuyPrice, response.BuyPrice);
            Assert.Equal(tradeRequest.SellPrice, response.SellPrice);
            Assert.Equal(tradeRequest.TradeDate, response.TradeDate);
            Assert.Equal(tradeRequest.TradeSecurity, response.TradeSecurity);
            Assert.Equal(tradeRequest.TradeStatus, response.TradeStatus);
            Assert.Equal(tradeRequest.Trader, response.Trader);
            Assert.Equal(tradeRequest.Benchmark, response.Benchmark);
            Assert.Equal(tradeRequest.Book, response.Book);        
            Assert.Equal(currentUserName, response.CreationName);
            Assert.NotNull(response.CreationDate);
            Assert.InRange(response.CreationDate!.Value, beforeAct, DateTime.Now);
            Assert.Empty(response.RevisionName);
            Assert.Null(response.RevisionDate);
            Assert.Equal(tradeRequest.DealName, response.DealName);
            Assert.Equal(tradeRequest.DealType, response.DealType);
            Assert.Equal(tradeRequest.SourceListId, response.SourceListId);
            Assert.Equal(tradeRequest.Side, response.Side);

            repository.Verify(repo => repo.AddAsync(It.Is<Trade>(t => t.Account == tradeRequest.Account
                                                        && t.AccountType == tradeRequest.AccountType
                                                        && t.BuyQuantity == tradeRequest.BuyQuantity
                                                        && t.SellQuantity == tradeRequest.SellQuantity
                                                        && t.BuyPrice == tradeRequest.BuyPrice
                                                        && t.SellPrice == tradeRequest.SellPrice
                                                        && t.TradeDate == tradeRequest.TradeDate
                                                        && t.TradeSecurity == tradeRequest.TradeSecurity
                                                        && t.TradeStatus == tradeRequest.TradeStatus
                                                        && t.Trader == tradeRequest.Trader
                                                        && t.Benchmark == tradeRequest.Benchmark
                                                        && t.Book == tradeRequest.Book
                                                        && t.CreationName == currentUserName
                                                        && t.CreationDate != null
                                                        && t.RevisionName == string.Empty
                                                        && t.RevisionDate == null
                                                        && t.DealName == tradeRequest.DealName
                                                        && t.DealType == tradeRequest.DealType
                                                        && t.SourceListId == tradeRequest.SourceListId
                                                        && t.Side == tradeRequest.Side)), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            int idToFind = 10;
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync((Trade?)null);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            TradeResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnTradeResponse_WhenIdExists()
        {
            //Arrange
            Trade existingTrade = GetNewTrade();
            int idToFind = existingTrade.TradeId;
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync(existingTrade);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            TradeResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);            
            Assert.Equal(existingTrade.TradeId, response!.TradeId);
            Assert.Equal(existingTrade.Account, response.Account);
            Assert.Equal(existingTrade.AccountType, response.AccountType);
            Assert.Equal(existingTrade.BuyQuantity, response.BuyQuantity);
            Assert.Equal(existingTrade.SellQuantity, response.SellQuantity);
            Assert.Equal(existingTrade.BuyPrice, response.BuyPrice);
            Assert.Equal(existingTrade.SellPrice, response.SellPrice);
            Assert.Equal(existingTrade.TradeDate, response.TradeDate);
            Assert.Equal(existingTrade.TradeSecurity, response.TradeSecurity);
            Assert.Equal(existingTrade.TradeStatus, response.TradeStatus);
            Assert.Equal(existingTrade.Trader, response.Trader);
            Assert.Equal(existingTrade.Benchmark, response.Benchmark);
            Assert.Equal(existingTrade.Book, response.Book);
            Assert.Equal(existingTrade.CreationName, response.CreationName);
            Assert.Equal(existingTrade.CreationDate, response.CreationDate);
            Assert.Equal(existingTrade.RevisionName, response.RevisionName);
            Assert.Equal(existingTrade.RevisionDate, response.RevisionDate);
            Assert.Equal(existingTrade.DealName, response.DealName);
            Assert.Equal(existingTrade.DealType, response.DealType);
            Assert.Equal(existingTrade.SourceListId, response.SourceListId);
            Assert.Equal(existingTrade.Side, response.Side);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnTradeResponse_WhenIdExists()
        {
            //Arrange            
            Trade existingTrade = GetNewTrade();
            TradeRequest tradeRequest = GetTradeRequest("_UpdatedData");
            string userName = "CurrentUser";
            DateTime? creationDate = existingTrade.CreationDate;
            string creationName = existingTrade.CreationName;
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(existingTrade.TradeId)).ReturnsAsync(existingTrade);
            var currentUserService = new Mock<ICurrentUserService>();
            currentUserService.Setup(c => c.UserName).Returns(userName);
            var service = new TradeService(repository.Object, currentUserService.Object);
            DateTime beforeAct = DateTime.Now;

            //Act
            TradeResponse? response = await service.UpdateAsync(existingTrade.TradeId, tradeRequest);

            //Assert
            Assert.NotNull(response);                        
            Assert.Equal(existingTrade.TradeId, response!.TradeId);
            Assert.Equal(tradeRequest.Account, response.Account);
            Assert.Equal(tradeRequest.AccountType, response.AccountType);
            Assert.Equal(tradeRequest.BuyQuantity, response.BuyQuantity);
            Assert.Equal(tradeRequest.SellQuantity, response.SellQuantity);
            Assert.Equal(tradeRequest.BuyPrice, response.BuyPrice);
            Assert.Equal(tradeRequest.SellPrice, response.SellPrice);
            Assert.Equal(tradeRequest.TradeDate, response.TradeDate);
            Assert.Equal(tradeRequest.TradeSecurity, response.TradeSecurity);
            Assert.Equal(tradeRequest.TradeStatus, response.TradeStatus);
            Assert.Equal(tradeRequest.Trader, response.Trader);
            Assert.Equal(tradeRequest.Benchmark, response.Benchmark);
            Assert.Equal(tradeRequest.Book, response.Book);
            Assert.Equal(creationDate, response.CreationDate);
            Assert.Equal(creationName, response.CreationName);            
            Assert.Equal(userName, response.RevisionName);
            Assert.NotNull(response.RevisionDate);
            Assert.InRange(response.RevisionDate!.Value, beforeAct, DateTime.Now);
            Assert.Equal(tradeRequest.DealName, response.DealName);
            Assert.Equal(tradeRequest.DealType, response.DealType);
            Assert.Equal(tradeRequest.SourceListId, response.SourceListId);
            Assert.Equal(tradeRequest.Side, response.Side);
            repository.Verify(repo => repo.UpdateAsync(It.Is<Trade>(t => t.TradeId == existingTrade.TradeId
                                                        && t.Account == tradeRequest.Account
                                                        && t.AccountType == tradeRequest.AccountType
                                                        && t.BuyQuantity == tradeRequest.BuyQuantity
                                                        && t.SellQuantity == tradeRequest.SellQuantity
                                                        && t.BuyPrice == tradeRequest.BuyPrice
                                                        && t.SellPrice == tradeRequest.SellPrice
                                                        && t.TradeDate == tradeRequest.TradeDate
                                                        && t.TradeSecurity == tradeRequest.TradeSecurity
                                                        && t.TradeStatus == tradeRequest.TradeStatus
                                                        && t.Trader == tradeRequest.Trader
                                                        && t.Benchmark == tradeRequest.Benchmark
                                                        && t.Book == tradeRequest.Book
                                                        && t.CreationName == creationName
                                                        && t.CreationDate == creationDate
                                                        && t.RevisionName == userName
                                                        && t.RevisionDate != null
                                                        && t.DealName == tradeRequest.DealName
                                                        && t.DealType == tradeRequest.DealType
                                                        && t.SourceListId == tradeRequest.SourceListId
                                                        && t.Side == tradeRequest.Side)), Times.Once);            
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            TradeRequest tradeRequest = GetTradeRequest("_UpdatedData");
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(1)).ReturnsAsync((Trade?)null);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            TradeResponse? response = await service.UpdateAsync(1, tradeRequest);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.UpdateAsync(It.IsAny<Trade>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange            
            Trade existingTrade = GetNewTrade();
            int idToDelete = existingTrade.TradeId;
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync(existingTrade);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            repository.Verify(repo => repo.DeleteAsync(existingTrade), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync((Trade?)null);
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            repository.Verify(repo => repo.DeleteAsync(It.IsAny<Trade>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoTrade()
        {
            //Arrange
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Trade>());
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            List<TradeResponse> response = await service.GetAllAsync();

            //Assert
            Assert.Empty(response);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenTradeExists()
        {
            //Arrange
            Trade existingTrade = GetNewTrade();
            var repository = new Mock<ITradeRepository>();
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Trade>() { existingTrade });
            var currentUserService = new Mock<ICurrentUserService>();
            var service = new TradeService(repository.Object, currentUserService.Object);

            //Act
            List<TradeResponse> response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Single(response);
            Assert.Equal(existingTrade.TradeId, response[0].TradeId);
            Assert.Equal(existingTrade.Account, response[0].Account);
            Assert.Equal(existingTrade.AccountType, response[0].AccountType);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        private Trade GetNewTrade()
        {
            count++;
            return new Trade
            {
                TradeId = count,
                Account = $"CompteTest{count}",
                AccountType = $"TypeTest{count}",
                BuyQuantity = 2* count,
                SellQuantity = 1* count,
                BuyPrice = 100.0+ count,
                SellPrice = 50.0+ count,
                TradeDate = new DateTime(2026, 12, 8).AddDays(count),
                TradeSecurity = $"SecurityTest{count}",
                TradeStatus = $"StatusTest{count}",
                Trader = $"TraderTest{count}",
                Benchmark = $"BenchmarkTest{count}",
                Book = $"BookTest{count}",
                CreationName = "User1",
                CreationDate = new DateTime(2026, 12, 8).AddDays(count),
                RevisionName = "User2",
                RevisionDate = new DateTime(2026, 12, 9).AddDays(count),
                DealName = $"DealTest{count}",
                DealType = $"DealTypeTest{count}",
                SourceListId = $"SourceListIdTest{count}",
                Side = $"SideTest{count}"
            };
        }

        private static TradeRequest GetTradeRequest(string flag)
        {
            return new TradeRequest
            {
                Account = $"CompteTest_{flag}",
                AccountType = $"TypeTest_{flag}",
                BuyQuantity = 20,
                SellQuantity = 10,
                BuyPrice = 1000.0,
                SellPrice = 500.0,
                TradeDate = new DateTime(2026, 11, 8),
                TradeSecurity = $"SecurityTest_{flag}",
                TradeStatus = $"StatusTest_{flag}",
                Trader = $"TraderTest_{flag}",
                Benchmark = $"BenchmarkTest_{flag}",
                Book = $"BookTest_{flag}",
                DealName = $"DealTest_{flag}",
                DealType = $"DealTypeTest_{flag}",
                SourceListId = $"SourceListIdTest_{flag}",
                Side = $"SideTest_{flag}"
            };
        }
    }
}

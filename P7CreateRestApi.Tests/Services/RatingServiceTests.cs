using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests.Services
{
    public class RatingServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnRatingResponse_WhenInputIsValid()
        {
            //Arrange            
            RatingRequest ratingRequest = new RatingRequest { MoodysRating = "Baa2", SandPRating="BBB-", FitchRating="BBB+", OrderNumber=1};
            var repository = new Mock<IRatingRepository>();
            var service = new RatingService(repository.Object);            

            //Act
            RatingResponse response = await service.CreateAsync(ratingRequest);

            //Assert
            Assert.Equal(ratingRequest.MoodysRating, response.MoodysRating);
            Assert.Equal(ratingRequest.SandPRating, response.SandPRating);
            Assert.Equal(ratingRequest.FitchRating, response.FitchRating);
            Assert.Equal(ratingRequest.OrderNumber, response.OrderNumber);         
            repository.Verify(repo => repo.AddAsync(It.Is<Rating>(r => r.MoodysRating == ratingRequest.MoodysRating
                                                        && r.SandPRating == ratingRequest.SandPRating
                                                        && r.FitchRating == ratingRequest.FitchRating
                                                        && r.OrderNumber == ratingRequest.OrderNumber)), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            int idToFind = 10;
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync((Rating?)null);
            var service = new RatingService(repository.Object);

            //Act
            RatingResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnRatingResponse_WhenIdExists()
        {
            //Arrange
            Rating existingRating = GetRating();
            int idToFind = existingRating.Id;
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync(existingRating);
            var service = new RatingService(repository.Object);

            //Act
            RatingResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingRating.Id, response!.Id);
            Assert.Equal(existingRating.MoodysRating, response.MoodysRating);
            Assert.Equal(existingRating.SandPRating, response.SandPRating);
            Assert.Equal(existingRating.FitchRating, response.FitchRating);
            Assert.Equal(existingRating.OrderNumber, response.OrderNumber);            
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnRatingResponse_WhenIdExists()
        {
            //Arrange            
            Rating existingRating = GetRating();
            RatingRequest ratingRequest = new RatingRequest { MoodysRating = "Baa2", SandPRating = "BBB-", FitchRating = "BBB+", OrderNumber = 2 };
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(existingRating.Id)).ReturnsAsync(existingRating);
            var service = new RatingService(repository.Object);            

            //Act
            RatingResponse? response = await service.UpdateAsync(existingRating.Id, ratingRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingRating.Id, response!.Id);
            Assert.Equal(ratingRequest.MoodysRating, response.MoodysRating);
            Assert.Equal(ratingRequest.SandPRating, response.SandPRating);
            Assert.Equal(ratingRequest.FitchRating, response.FitchRating);
            Assert.Equal(ratingRequest.OrderNumber, response.OrderNumber);            
            repository.Verify(repo => repo.UpdateAsync(It.Is<Rating>(c => c.Id == existingRating.Id
                                                        && c.MoodysRating == ratingRequest.MoodysRating
                                                        && c.SandPRating == ratingRequest.SandPRating
                                                        && c.FitchRating == ratingRequest.FitchRating
                                                        && c.OrderNumber == ratingRequest.OrderNumber)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            RatingRequest ratingRequest = new RatingRequest { MoodysRating = "Baa2", SandPRating = "BBB-", FitchRating = "BBB+", OrderNumber = 2 };
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(1)).ReturnsAsync((Rating?)null);
            var service = new RatingService(repository.Object);

            //Act
            RatingResponse? response = await service.UpdateAsync(1, ratingRequest);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.UpdateAsync(It.IsAny<Rating>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange            
            Rating existingRating = GetRating();
            int idToDelete = existingRating.Id;
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync(existingRating);
            var service = new RatingService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            repository.Verify(repo => repo.DeleteAsync(existingRating), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync((Rating?)null);
            var service = new RatingService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            repository.Verify(repo => repo.DeleteAsync(It.IsAny<Rating>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoRating()
        {
            //Arrange
            var repository = new Mock<IRatingRepository>();
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Rating>());
            var service = new RatingService(repository.Object);

            //Act
            List<RatingResponse> response = await service.GetAllAsync();

            //Assert
            Assert.Empty(response);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenRatingExists()
        {
            //Arrange
            Rating existingRating = GetRating();
            var repository = new Mock<IRatingRepository>();

            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Rating>() { existingRating });
            var service = new RatingService(repository.Object);

            //Act
            List<RatingResponse> response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Single(response);
            Assert.Equal(existingRating.Id, response[0].Id);
            Assert.Equal(existingRating.MoodysRating, response[0].MoodysRating);
            Assert.Equal(existingRating.SandPRating, response[0].SandPRating);
            Assert.Equal(existingRating.FitchRating, response[0].FitchRating);
            Assert.Equal(existingRating.OrderNumber, response[0].OrderNumber);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        private static Rating GetRating()
        {
            return new Rating
            {
                Id = 1,
                MoodysRating = "Baa1",
                SandPRating = "BBB+",
                FitchRating = "BBB-",
                OrderNumber = 1                
            };
        }
    }
}

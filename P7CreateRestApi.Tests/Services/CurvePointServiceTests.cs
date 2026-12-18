using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7CreateRestApi.Tests.Services
{
    public class CurvePointServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnCurvePointResponse_WhenInputIsValid()
        {
            //Arrange            
            CurvePointRequest curvePointRequest = new CurvePointRequest { CurveId = 1, AsOfDate = new DateTime(2026,12,9), Term = 6, CurvePointValue = 80 };
            var repository = new Mock<ICurvePointRepository>();
            var service = new CurvePointService(repository.Object);
            DateTime beforeAct = DateTime.Now;

            //Act
            CurvePointResponse response = await service.CreateAsync(curvePointRequest);

            //Assert
            Assert.Equal(curvePointRequest.CurveId, response.CurveId);
            Assert.Equal(curvePointRequest.AsOfDate, response.AsOfDate);
            Assert.Equal(curvePointRequest.Term, response.Term);
            Assert.Equal(curvePointRequest.CurvePointValue, response.CurvePointValue);
            Assert.NotNull(response.CreationDate);
            Assert.InRange(response.CreationDate!.Value, beforeAct, DateTime.Now);
            repository.Verify(repo => repo.AddAsync(It.Is<CurvePoint>(c => c.CurveId == curvePointRequest.CurveId
                                                        && c.AsOfDate == curvePointRequest.AsOfDate
                                                        && c.Term == curvePointRequest.Term
                                                        && c.CurvePointValue == curvePointRequest.CurvePointValue
                                                        && c.CreationDate != null)), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            int idToFind = 10;
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync((CurvePoint?)null);
            var service = new CurvePointService(repository.Object);

            //Act
            CurvePointResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnCurvePointResponse_WhenIdExists()
        {
            //Arrange
            CurvePoint existingCurvePoint = GetCurvePoint();
            int idToFind = existingCurvePoint.Id;
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync(existingCurvePoint);            
            var service = new CurvePointService(repository.Object);

            //Act
            CurvePointResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingCurvePoint.Id, response!.Id);
            Assert.Equal(existingCurvePoint.CurveId, response.CurveId);
            Assert.Equal(existingCurvePoint.AsOfDate, response.AsOfDate);
            Assert.Equal(existingCurvePoint.Term, response.Term);
            Assert.Equal(existingCurvePoint.CurvePointValue, response.CurvePointValue);
            Assert.Equal(existingCurvePoint.CreationDate, response.CreationDate);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnCurvePointResponse_WhenIdExists()
        {
            //Arrange            
            CurvePoint existingCurvePoint = GetCurvePoint();
            CurvePointRequest curvePointRequest = new CurvePointRequest {CurveId = 4, Term = 15, CurvePointValue= 45, AsOfDate = new DateTime(2026, 12, 5) };
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(existingCurvePoint.Id)).ReturnsAsync(existingCurvePoint);            
            var service = new CurvePointService(repository.Object);
            DateTime? originalCreationDate = existingCurvePoint.CreationDate;

            //Act
            CurvePointResponse? response = await service.UpdateAsync(existingCurvePoint.Id, curvePointRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingCurvePoint.Id, response!.Id);
            Assert.Equal(curvePointRequest.CurveId, response.CurveId);            
            Assert.Equal(curvePointRequest.AsOfDate, response.AsOfDate);            
            Assert.Equal(curvePointRequest.Term, response.Term);
            Assert.Equal(curvePointRequest.CurvePointValue, response.CurvePointValue);
            Assert.Equal(originalCreationDate, response.CreationDate);                        
            repository.Verify(repo => repo.UpdateAsync(It.Is<CurvePoint>(c => c.Id == existingCurvePoint.Id
                                                        && c.CurveId == curvePointRequest.CurveId
                                                        && c.Term == curvePointRequest.Term
                                                        && c.CurvePointValue == curvePointRequest.CurvePointValue
                                                        && c.AsOfDate == curvePointRequest.AsOfDate)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            CurvePointRequest curvePointRequest = new CurvePointRequest { CurveId = 4, Term = 15, CurvePointValue = 45, AsOfDate = new DateTime(2026, 12, 5) };
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(1)).ReturnsAsync((CurvePoint?)null);            
            var service = new CurvePointService(repository.Object);

            //Act
            CurvePointResponse? response = await service.UpdateAsync(1, curvePointRequest);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.UpdateAsync(It.IsAny<CurvePoint>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange            
            CurvePoint existingCurvePoint = GetCurvePoint();
            int idToDelete = existingCurvePoint.Id;
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync(existingCurvePoint);            
            var service = new CurvePointService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            repository.Verify(repo => repo.DeleteAsync(existingCurvePoint), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync((CurvePoint?)null);            
            var service = new CurvePointService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            repository.Verify(repo => repo.DeleteAsync(It.IsAny<CurvePoint>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoCurvePoint()
        {
            //Arrange
            var repository = new Mock<ICurvePointRepository>();
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<CurvePoint>());            
            var service = new CurvePointService(repository.Object);

            //Act
            List<CurvePointResponse> response = await service.GetAllAsync();

            //Assert
            Assert.Empty(response);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenCurvePointExists()
        {
            //Arrange
            CurvePoint existingCurvePoint = GetCurvePoint();
            var repository = new Mock<ICurvePointRepository>();
            
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<CurvePoint>() { existingCurvePoint });            
            var service = new CurvePointService(repository.Object);

            //Act
            List<CurvePointResponse> response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Single(response);
            Assert.Equal(existingCurvePoint.Id, response[0].Id);
            Assert.Equal(existingCurvePoint.CurveId, response[0].CurveId);
            Assert.Equal(existingCurvePoint.Term, response[0].Term);            
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        private static CurvePoint GetCurvePoint()
        {
            return new CurvePoint
            {
                Id = 1,
                CurveId = 3,
                AsOfDate = new DateTime(2026,12,1),
                Term = 18,
                CurvePointValue = 30,
                CreationDate = DateTime.Now.AddDays(-3)
            };
        }
    }
}

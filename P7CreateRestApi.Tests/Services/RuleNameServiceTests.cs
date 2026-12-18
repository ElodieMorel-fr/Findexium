using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests.Services
{
    public class RuleNameServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnRuleNameResponse_WhenInputIsValid()
        {
            //Arrange            
            RuleNameRequest ruleNameRequest = new RuleNameRequest
            {
                Name = "Règle n°2",
                Description = "Description de la règle 2",
                Json = "Code JSON 2",
                Template = "Template 2",
                SqlStr = "Code SQL Str 2",
                SqlPart = "Code SQL Part 2"
            };
            var repository = new Mock<IRuleNameRepository>();
            var service = new RuleNameService(repository.Object);

            //Act
            RuleNameResponse response = await service.CreateAsync(ruleNameRequest);

            //Assert
            Assert.Equal(ruleNameRequest.Name, response.Name);
            Assert.Equal(ruleNameRequest.Description, response.Description);
            Assert.Equal(ruleNameRequest.Json, response.Json);
            Assert.Equal(ruleNameRequest.Template, response.Template);
            Assert.Equal(ruleNameRequest.SqlStr, response.SqlStr);
            Assert.Equal(ruleNameRequest.SqlPart, response.SqlPart);
            repository.Verify(repo => repo.AddAsync(It.Is<RuleName>(r => r.Name == ruleNameRequest.Name
                                                        && r.Description == ruleNameRequest.Description
                                                        && r.Json == ruleNameRequest.Json
                                                        && r.Template == ruleNameRequest.Template
                                                        && r.SqlStr == ruleNameRequest.SqlStr                                                        
                                                        && r.SqlPart == ruleNameRequest.SqlPart)), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            int idToFind = 10;
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync((RuleName?)null);
            var service = new RuleNameService(repository.Object);

            //Act
            RuleNameResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnRuleNameResponse_WhenIdExists()
        {
            //Arrange
            RuleName existingRuleName = GetRuleName();
            int idToFind = existingRuleName.Id;
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(idToFind)).ReturnsAsync(existingRuleName);
            var service = new RuleNameService(repository.Object);

            //Act
            RuleNameResponse? response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingRuleName.Id, response!.Id);
            Assert.Equal(existingRuleName.Name, response.Name);
            Assert.Equal(existingRuleName.Description, response.Description);
            Assert.Equal(existingRuleName.Json, response.Json);
            Assert.Equal(existingRuleName.Template, response.Template);
            Assert.Equal(existingRuleName.SqlStr, response.SqlStr);
            Assert.Equal(existingRuleName.SqlPart, response.SqlPart);
            repository.Verify(repo => repo.FindByIdAsync(idToFind), Times.Once);
        }
                        
        [Fact]
        public async Task UpdateAsync_ReturnRuleNameResponse_WhenIdExists()
        {
            //Arrange            
            RuleName existingRuleName = GetRuleName();
            RuleNameRequest ruleNameRequest = new RuleNameRequest
            {
                Name = "Règle n°2",
                Description = "Description de la règle 2",
                Json = "Code JSON 2",
                Template = "Template 2",
                SqlStr = "Code SQL Str 2",
                SqlPart = "Code SQL Part 2"
            };
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(existingRuleName.Id)).ReturnsAsync(existingRuleName);
            var service = new RuleNameService(repository.Object);

            //Act
            RuleNameResponse? response = await service.UpdateAsync(existingRuleName.Id, ruleNameRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(existingRuleName.Id, response!.Id);
            Assert.Equal(ruleNameRequest.Name, response.Name);
            Assert.Equal(ruleNameRequest.Description, response.Description);
            Assert.Equal(ruleNameRequest.Json, response.Json);
            Assert.Equal(ruleNameRequest.Template, response.Template);
            Assert.Equal(ruleNameRequest.SqlStr, response.SqlStr);
            Assert.Equal(ruleNameRequest.SqlPart, response.SqlPart);
            repository.Verify(repo => repo.UpdateAsync(It.Is<RuleName>(r => r.Id == existingRuleName.Id
                                                        && r.Name == ruleNameRequest.Name
                                                        && r.Description == ruleNameRequest.Description
                                                        && r.Json == ruleNameRequest.Json
                                                        && r.Template == ruleNameRequest.Template
                                                        && r.SqlStr == ruleNameRequest.SqlStr
                                                        && r.SqlPart == ruleNameRequest.SqlPart)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange                                    
            RuleNameRequest ruleNameRequest = new RuleNameRequest
            {
                Name = "Règle n°2",
                Description = "Description de la règle 2",
                Json = "Code JSON 2",
                Template = "Template 2",
                SqlStr = "Code SQL Str 2",
                SqlPart = "Code SQL Part 2"
            };
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(1)).ReturnsAsync((RuleName?)null);
            var service = new RuleNameService(repository.Object);

            //Act
            RuleNameResponse? response = await service.UpdateAsync(1, ruleNameRequest);

            //Assert
            Assert.Null(response);
            repository.Verify(repo => repo.UpdateAsync(It.IsAny<RuleName>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange            
            RuleName existingRuleName = GetRuleName();
            int idToDelete = existingRuleName.Id;
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync(existingRuleName);
            var service = new RuleNameService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            repository.Verify(repo => repo.DeleteAsync(existingRuleName), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.FindByIdAsync(idToDelete)).ReturnsAsync((RuleName?)null);
            var service = new RuleNameService(repository.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            repository.Verify(repo => repo.DeleteAsync(It.IsAny<RuleName>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoRuleName()
        {
            //Arrange
            var repository = new Mock<IRuleNameRepository>();
            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<RuleName>());
            var service = new RuleNameService(repository.Object);

            //Act
            List<RuleNameResponse> response = await service.GetAllAsync();

            //Assert
            Assert.Empty(response);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenRuleNameExists()
        {
            //Arrange
            RuleName existingRuleName = GetRuleName();
            var repository = new Mock<IRuleNameRepository>();

            repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<RuleName>() { existingRuleName });
            var service = new RuleNameService(repository.Object);

            //Act
            List<RuleNameResponse> response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Single(response);
            Assert.Equal(existingRuleName.Id, response[0].Id);
            Assert.Equal(existingRuleName.Name, response[0].Name);
            Assert.Equal(existingRuleName.Description, response[0].Description);
            Assert.Equal(existingRuleName.Json, response[0].Json);
            Assert.Equal(existingRuleName.Template, response[0].Template);
            Assert.Equal(existingRuleName.SqlStr, response[0].SqlStr);
            Assert.Equal(existingRuleName.SqlPart, response[0].SqlPart);
            repository.Verify(repo => repo.GetAllAsync(), Times.Once);
        }

        private static RuleName GetRuleName()
        {
            return new RuleName
            {
                Id = 1,
                Name = "Règle n°1",
                Description="Description de la règle 1",
                Json = "Code JSON 1",
                Template = "Template 1",
                SqlStr ="Code SQL Str 1",
                SqlPart="Code SQL Part 1"
            };
        }
    }
}

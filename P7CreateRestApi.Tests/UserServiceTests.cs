using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Exceptions;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class UserServiceTests
    {
        private readonly Mock<UserManager<User>> _userManager;
        private readonly Mock<RoleManager<IdentityRole<int>>> _roleManager;
        private readonly Mock<ITransactionManager> _transactionManager;
        private readonly Mock<IDbContextTransaction> _transaction;

        public UserServiceTests()
        {
            var userStore = new Mock<IUserStore<User>>();
            _userManager = new Mock<UserManager<User>>(userStore.Object, null, null, null, null, null, null, null, null);                        
           
            var roleStore = new Mock<IRoleStore<IdentityRole<int>>>();
            _roleManager = new Mock<RoleManager<IdentityRole<int>>>(roleStore.Object, null, null, null, null);

            _transaction = new Mock<IDbContextTransaction>();
            _transactionManager = new Mock<ITransactionManager>();
            _transactionManager
                .Setup(t => t.BeginTransactionAsync())
                .ReturnsAsync(_transaction.Object);
        }

        [Fact]
        public async Task CreateAsync_ThrowBusinessException_WhenIdentityFailed()
        {
            //Arrange
            UserRequest userRequest = new UserRequest { UserName = "InvalidUser", Password = "Password", FullName = "Données utilisateur incorrectes", Role = "Role" };                        
            var identityFailed = IdentityResult.Failed( new IdentityError { Code = "XXX", Description = "Une Erreur Identity" });
            _userManager.Setup(u => u.CreateAsync(It.IsAny<User>(), userRequest.Password)).ReturnsAsync(identityFailed);
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);
            BusinessException? exceptionResult = null;

            //Act
            try
            {
               await service.CreateAsync(userRequest);
            }
            catch (BusinessException ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            Assert.Equal("Une Erreur Identity", exceptionResult!.Message);
            _roleManager.Verify(r => r.RoleExistsAsync(It.IsAny<string>()), Times.Never);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_ReturnUser_WhenIdentitySuccess()
        {
            //Arrange
            UserRequest userRequest = new UserRequest { UserName = "ValidUser", Password = "Good!", FullName = "Données utilisateur correctes", Role = "Role" };                      
            _userManager.Setup(u => u.CreateAsync(It.IsAny<User>(), userRequest.Password)).ReturnsAsync(IdentityResult.Success);
            _roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);
            _userManager.Setup(r => r.AddToRoleAsync(It.IsAny<User>(), userRequest.Role)).ReturnsAsync(IdentityResult.Success);
            _userManager.SetupSequence(r => r.GetRolesAsync(It.IsAny<User>()))
                .ReturnsAsync(new List<string>()) // First call returns empty list (the user has no role at this time)
                .ReturnsAsync(new List<string> { userRequest.Role }); // Second call returns the role (after creation)
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);
            
            //Act           
            var response =  await service.CreateAsync(userRequest);
            
            //Assert
            Assert.NotNull(response);
            Assert.Equal(userRequest.UserName, response.UserName);
            Assert.Equal(userRequest.FullName, response.FullName);
            Assert.Equal(userRequest.Role, response.Role);
            _roleManager.Verify(r => r.RoleExistsAsync(It.IsAny<string>()), Times.Once);
            _userManager.Verify(r => r.GetRolesAsync(It.IsAny<User>()), Times.Exactly(2));
            _userManager.Verify(r => r.AddToRoleAsync(It.IsAny<User>(),userRequest.Role), Times.Once);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}

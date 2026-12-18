using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using MockQueryable.Moq;
using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Exceptions;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests.Services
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
            _userManager.Verify(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Once);
            _roleManager.Verify(r => r.RoleExistsAsync(It.IsAny<string>()), Times.Never);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_ThrowBusinessException_WhenRoleDoesNotExist()
        {
            //Arrange
            UserRequest userRequest = new UserRequest { UserName = "ValidUser", Password = "Password", FullName = "Données utilisateur correctes", Role = "InvalidRole" };            
            _userManager.Setup(u => u.CreateAsync(It.IsAny<User>(), userRequest.Password)).ReturnsAsync(IdentityResult.Success);            
            _roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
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
            Assert.Equal($"Le rôle '{userRequest.Role}' n'existe pas en base!", exceptionResult!.Message);
            _userManager.Verify(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Once);
            _roleManager.Verify(r => r.RoleExistsAsync(It.IsAny<string>()), Times.Once);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_ReturnUser_WhenIdentitySuccess()
        {
            //Arrange
            UserRequest userRequest = new UserRequest { UserName = "ValidUser", Password = "Good!", FullName = "Données utilisateur correctes", Role = "Role" };                      
            _userManager.Setup(u => u.CreateAsync(It.IsAny<User>(), userRequest.Password)).ReturnsAsync(IdentityResult.Success);
            _roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);
            _userManager.Setup(u => u.AddToRoleAsync(It.IsAny<User>(), userRequest.Role)).ReturnsAsync(IdentityResult.Success);
            _userManager.SetupSequence(u => u.GetRolesAsync(It.IsAny<User>()))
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
            _userManager.Verify(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Once);
            _roleManager.Verify(r => r.RoleExistsAsync(It.IsAny<string>()), Times.Once);
            _userManager.Verify(u => u.GetRolesAsync(It.IsAny<User>()), Times.Exactly(2));
            _userManager.Verify(u => u.AddToRoleAsync(It.IsAny<User>(),userRequest.Role), Times.Once);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange
            int idToFind = 10;            
            _userManager.Setup(u => u.FindByIdAsync(idToFind.ToString())).ReturnsAsync((User?) null!);
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.FindByIdAsync(idToFind);
            
            //Assert
            Assert.Null(response);
        }

        [Fact]
        public async Task FindByIdAsync_ReturnUser_WhenIdExists()
        {
            //Arrange
            int idToFind = 10;
            User foundUser = GetUser(idToFind);
            _userManager.Setup(u => u.FindByIdAsync(idToFind.ToString())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string> {"Role1"});
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(idToFind, response!.Id);
            Assert.Equal(foundUser.UserName, response.UserName);
            Assert.Equal(foundUser.FullName, response.FullName);            
            Assert.Equal("Role1", response.Role);            
        }

        [Fact]
        public async Task FindByIdAsync_ReturnUserWithEmptyRole_WhenUserHasNoRole()
        {
            //Arrange
            int idToFind = 10;
            User foundUser = GetUser(idToFind);
            _userManager.Setup(u => u.FindByIdAsync(idToFind.ToString())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.GetRolesAsync(foundUser)).ReturnsAsync(new List<string>());
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.FindByIdAsync(idToFind);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(idToFind, response!.Id);
            Assert.Equal(string.Empty, response.Role);
        }

        [Fact]
        public async Task UpdateAsync_ReturnNull_WhenIdDoesNotExist()
        {
            //Arrange
            int idToUpdate = 8;           
            UserRequest userRequest = new UserRequest { UserName = "OtherUserName", Password = "OtherPassword", FullName = "Nouvelles données pour l'utilisateur", Role = "OtherRole" };            
            _userManager.Setup(u => u.FindByIdAsync(idToUpdate.ToString())).ReturnsAsync((User?) null!);            
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);            

            //Act
            var response =  await service.UpdateAsync(idToUpdate, userRequest);            
            
            //Assert
            Assert.Null(response);            

        }

        [Fact]
        public async Task UpdateAsync_ThrowBusinessException_WhenIdentityFailed()
        {
            //Arrange
            int idToUpdate = 10;
            User foundUser = GetUser(idToUpdate);
            UserRequest userRequest = new UserRequest {UserName = "OtherUserName", Password = "OtherPassword", FullName = "Nouvelles données pour l'utilisateur", Role = "OtherRole" };
            var identityFailed = IdentityResult.Failed(new IdentityError { Code = "XXX", Description = "Une Erreur Identity" });
            _userManager.Setup(u => u.FindByIdAsync(idToUpdate.ToString())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.UpdateAsync(It.IsAny<User>())).ReturnsAsync(identityFailed);
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);
            BusinessException? exceptionResult = null;

            //Act
            try
            {
                await service.UpdateAsync(idToUpdate, userRequest);
            }
            catch (BusinessException ex)
            {
                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            Assert.Equal("Une Erreur Identity", exceptionResult!.Message);            
            _userManager.Verify(u => u.RemoveFromRolesAsync(It.IsAny<User>(), It.IsAny<IList<string>>()), Times.Never);
            _userManager.Verify(u => u.RemovePasswordAsync(It.IsAny<User>()), Times.Never);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ReturnUser_WhenIdentitySuccessAndOtherRole()
        {
            //Arrange
            int idToUpdate = 10;
            User foundUser = GetUser(idToUpdate);
            UserRequest userRequest = new UserRequest { UserName = "OtherName", Password = "OtherPassword", FullName = "OtherFullName", Role = "OtherRole"};            
            _userManager.Setup(u => u.FindByIdAsync(idToUpdate.ToString())).ReturnsAsync(foundUser);
            _roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);
            _userManager.SetupSequence(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string> {"Role"}) //First call returns role before modification
                                                                              .ReturnsAsync(new List<string> {userRequest.Role}); //Seconde call returns role after modification
            _userManager.Setup(u => u.UpdateAsync(It.IsAny<User>())).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.RemoveFromRolesAsync(It.IsAny<User>(), It.IsAny<IList<string>>())).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.RemovePasswordAsync(It.IsAny<User>())).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(u => u.AddPasswordAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);            

            //Act
            var response = await service.UpdateAsync(idToUpdate, userRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(idToUpdate, response!.Id);
            Assert.Equal(userRequest.UserName, response.UserName);
            Assert.Equal(userRequest.FullName, response.FullName);
            Assert.Equal(userRequest.Role, response.Role);
            _userManager.Verify(u => u.UpdateAsync(foundUser), Times.Once);
            _userManager.Verify(u => u.RemoveFromRolesAsync(foundUser, new List<string>{ "Role"}), Times.Once);
            _userManager.Verify(u => u.AddToRoleAsync(foundUser, userRequest.Role), Times.Once);
            _userManager.Verify(u => u.RemovePasswordAsync(foundUser), Times.Once);
            _userManager.Verify(u => u.AddPasswordAsync(foundUser, userRequest.Password), Times.Once);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnUser_WhenIdentitySuccessAndSameRoleAndNoPasswordGiven()
        {
            //Arrange
            int idToUpdate = 10;
            string userRole = "SameRole";            
            User foundUser = GetUser(idToUpdate);
            UserRequest userRequest = new UserRequest { UserName = foundUser.UserName, FullName = foundUser.FullName, Role = userRole };
            _userManager.Setup(u => u.FindByIdAsync(idToUpdate.ToString())).ReturnsAsync(foundUser);
            _roleManager.Setup(r => r.RoleExistsAsync(It.IsAny<string>())).ReturnsAsync(true);
            _userManager.Setup(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string> { userRole });                                                                              
            _userManager.Setup(u => u.UpdateAsync(It.IsAny<User>())).ReturnsAsync(IdentityResult.Success);
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.UpdateAsync(idToUpdate, userRequest);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(idToUpdate, response!.Id);
            Assert.Equal(userRequest.UserName, response.UserName);
            Assert.Equal(userRequest.FullName, response.FullName);
            Assert.Equal(userRequest.Role, response.Role);
            _userManager.Verify(u => u.UpdateAsync(foundUser), Times.Once);
            _userManager.Verify(u => u.RemoveFromRolesAsync(foundUser, It.IsAny<List<string>>()), Times.Never);
            _userManager.Verify(u => u.AddToRoleAsync(foundUser, userRequest.Role), Times.Never);
            _userManager.Verify(u => u.RemovePasswordAsync(foundUser), Times.Never);
            _userManager.Verify(u => u.AddPasswordAsync(foundUser, It.IsAny<string>()), Times.Never);
            _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnTrue_WhenIdExists()
        {
            //Arrange                        
            int idToDelete = 10;            
            User foundUser = GetUser(idToDelete);
            _userManager.Setup(u => u.FindByIdAsync(idToDelete.ToString())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.DeleteAsync(It.IsAny<User>())).ReturnsAsync(IdentityResult.Success);
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);          

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.True(response);
            _userManager.Verify(u => u.DeleteAsync(foundUser), Times.Once);
            
        }

        [Fact]
        public async Task DeleteAsync_ReturnFalse_WhenIdDoesNotExist()
        {
            //Arrange                        
            int idToDelete = 3;                        
            _userManager.Setup(u => u.FindByIdAsync(idToDelete.ToString())).ReturnsAsync((User?) null!);            
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            bool response = await service.DeleteAsync(idToDelete);

            //Assert
            Assert.False(response);
            _userManager.Verify(u => u.DeleteAsync(It.IsAny<User>()), Times.Never);           
        }

        [Fact]
        public async Task GetAllAsync_ReturnEmptyList_WhenNoUser()
        {
            //Arrange
            var existingUsers = new List<User>();
            _userManager.Setup(u => u.Users).Returns(existingUsers.BuildMock());       
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Empty(response);
        }

        [Fact]
        public async Task GetAllAsync_ReturnList_WhenUserExists()
        {
            //Arrange
            var existingUsers = new List<User>(new List<User> {GetUser(1), GetUser(2)});
            _userManager.Setup(u => u.Users).Returns(existingUsers.BuildMock());
            _userManager.SetupSequence(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string> { "RoleUser1" })
                                                                              .ReturnsAsync(new List<string> { "RoleUser2" });
            var service = new UserService(_userManager.Object, _roleManager.Object, _transactionManager.Object);

            //Act
            var response = await service.GetAllAsync();

            //Assert
            Assert.NotNull(response);
            Assert.NotEmpty(response);
            Assert.Equal(2 , response.Count);
            Assert.Equal(existingUsers[0].UserName, response[0].UserName);            
            Assert.Equal("RoleUser1", response[0].Role);
            Assert.Equal(existingUsers[1].UserName, response[1].UserName);
            Assert.Equal("RoleUser2", response[1].Role);            
        }

        private User GetUser(int id)
        {
            return new User
            {
                Id = id,
                UserName=$"User{id}",
                FullName=$"Nom de l'utilisateur{id}"               
            };
        }        

    }
}

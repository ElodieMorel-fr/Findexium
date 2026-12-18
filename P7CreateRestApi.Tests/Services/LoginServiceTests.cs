using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Models;
using P7CreateRestApi.Options;
using P7CreateRestApi.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace P7CreateRestApi.Tests.Services
{
    public class LoginServiceTests
    {   
        private readonly Mock<UserManager<User>> _userManager;      

        public LoginServiceTests()
        {
            var userStore = new Mock<IUserStore<User>>();
            _userManager = new Mock<UserManager<User>>(userStore.Object, null, null, null, null, null, null, null, null);            
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task LoginAsync_ThrowException_WhenJWTKeyIsNullOrEmpty(string? jwtKey)
        {
            //Arrange
            var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { Key = jwtKey! });
            var loginModel = new LoginModel { UserName = "User1", Password = "Password1" };
            var service = new LoginService(_userManager.Object, options);
            InvalidOperationException? exceptionResult = null;

            //Act
            try
            {
                var token = await service.LoginAsync(loginModel);
            }
            catch (InvalidOperationException ex)
            {

                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            Assert.Equal("Le secret 'JWT:Key' doit être configuré !", exceptionResult!.Message);
        }


        [Fact]
        public async Task LoginAsync_ThrowException_WhenJWTKeyLengthTooShort()
        {
            //Arrange
            var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { Key = "TooShort"});
            var loginModel = new LoginModel { UserName = "User1", Password = "Password1" };
            var service = new LoginService(_userManager.Object, options);
            InvalidOperationException? exceptionResult = null;

            //Act
            try
            {
                var token = await service.LoginAsync(loginModel);
            }
            catch (InvalidOperationException ex)
            {

                exceptionResult = ex;
            }

            //Assert
            Assert.NotNull(exceptionResult);
            Assert.Equal("Le secret 'JWT:Key' doit contenir au moins 32 caractères !", exceptionResult!.Message);
        }

        [Fact]
        public async Task LoginAsync_ReturnNull_WhenUserNotFound()
        {
            //Arrange
            var options = GetJWTGoodConfiguration();
            var loginModel = new LoginModel { UserName = "User1", Password = "Password1" };
            _userManager.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User?) null!);
            var service = new LoginService(_userManager.Object, options);            

            //Act
            var token = await service.LoginAsync(loginModel);            

            //Assert
            Assert.Null(token);           
        }

        [Fact]
        public async Task LoginAsync_ReturnNull_WhenInvalidPassword()
        {
            //Arrange
            var options = GetJWTGoodConfiguration();
            var loginModel = new LoginModel { UserName = "User1", Password = "BadPassword" };
            User foundUser = new User { Id = 1, UserName = loginModel.UserName};
            _userManager.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(false);
            var service = new LoginService(_userManager.Object, options);

            //Act
            var token = await service.LoginAsync(loginModel);

            //Assert
            Assert.Null(token);            
            _userManager.Verify(u => u.FindByNameAsync(loginModel.UserName), Times.Once);
            _userManager.Verify(u => u.CheckPasswordAsync(It.IsAny<User>(), loginModel.Password), Times.Once);
            _userManager.Verify(u => u.GetRolesAsync(It.IsAny<User>()), Times.Never);
        }


        [Fact]
        public async Task LoginAsync_ReturnToken_WhenUserIsFound()
        {
            //Arrange
            var options = GetJWTGoodConfiguration();
            var loginModel = new LoginModel { UserName = "User1", Password = "Password1" };
            User foundUser =  new User {Id = 1, UserName = "User1"};
            string userRole = "Role1";
            _userManager.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(true);
            _userManager.Setup(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string>(){ userRole });
            var service = new LoginService(_userManager.Object, options);

            //Act
            var token = await service.LoginAsync(loginModel);

            //Assert
            Assert.NotNull(token);
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.Equal(options.Value.Issuer, jwt.Issuer);
            Assert.Equal(options.Value.Audience, jwt.Audiences.First());
            Assert.Equal(foundUser.Id.ToString(), jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            Assert.Equal(loginModel.UserName, jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
            Assert.Equal(userRole, jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
            _userManager.Verify(u => u.FindByNameAsync(loginModel.UserName), Times.Once);
            _userManager.Verify(u => u.CheckPasswordAsync(It.IsAny<User>(), loginModel.Password), Times.Once);
            _userManager.Verify(u => u.GetRolesAsync(It.IsAny<User>()), Times.Once);           
            
        }

        [Fact]
        public async Task LoginAsync_ReturnToken_WithEmptyNameClaim_WhenUserNameIsNull()
        {
            //Arrange
            var options = GetJWTGoodConfiguration();
            var loginModel = new LoginModel { UserName = "User1", Password = "Password1" };
            User foundUser = new User { Id = 1, UserName = null };
            _userManager.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(foundUser);
            _userManager.Setup(u => u.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(true);
            _userManager.Setup(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string>());
            var service = new LoginService(_userManager.Object, options);

            //Act
            var token = await service.LoginAsync(loginModel);

            //Assert
            Assert.NotNull(token);
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.Equal(string.Empty, jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
            Assert.DoesNotContain(jwt.Claims, c => c.Type == ClaimTypes.Role);
        }

        private IOptions<JwtOptions> GetJWTGoodConfiguration()
        {
            return Microsoft.Extensions.Options.Options.Create(new JwtOptions
            {
                Key = "Jwt_Option_is_Configured_with_Valid_Lenght",
                Audience = "API",
                Issuer = "Application",
                ExpirationTime = 10
            });
        }
    }
}

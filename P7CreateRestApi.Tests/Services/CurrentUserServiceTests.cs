using Microsoft.AspNetCore.Http;
using Moq;
using P7CreateRestApi.Services;
using System.Security.Claims;

namespace P7CreateRestApi.Tests.Services
{
    public class CurrentUserServiceTests
    {

        [Fact]
        public void UserName_ReturnsName_WhenUserIsAuthenticated()
        {
            //Arrange
            var claims = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "User1") }, "TestAuth");
            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(claims) };
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns(httpContext);
            var service = new CurrentUserService(accessor.Object);

            //Act
            var response = service.UserName;

            //Assert
            Assert.Equal("User1", response);
        }


        [Fact]
        public void UserName_ReturnsEmpty_WhenHttpContextIsNull()
        {
            //Arrange
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns((HttpContext?) null);
            var service = new CurrentUserService(accessor.Object);

            //Act
            var response = service.UserName;

            //Assert
            Assert.Equal(string.Empty, response);
        }


        [Fact]
        public void UserName_ReturnsEmpty_WhenUserIsAnonymous()
        {
            //Arrange
            // => DefaultHttpContext : identité vide, donc Identity.Name == null
            var httpContext = new DefaultHttpContext();
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns(httpContext);
            var service = new CurrentUserService(accessor.Object);

            //Act
            var response = service.UserName;

            //Assert
            Assert.Equal(string.Empty, response);
        }


        [Fact]
        public void UserName_ReturnsEmpty_WhenPrincipalHasNoIdentity()
        {
            //Arrange
            //=> ClaimsPrincipal sans aucune identité : Identity == null
            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal() };
            var accessor = new Mock<IHttpContextAccessor>();
            accessor.Setup(a => a.HttpContext).Returns(httpContext);
            var service = new CurrentUserService(accessor.Object);

            //Act
            var response = service.UserName;

            //Assert
            Assert.Equal(string.Empty, response);
        }

    }
}

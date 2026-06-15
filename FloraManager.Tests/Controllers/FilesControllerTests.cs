using FloraManager.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FloraManager.Tests.Controllers
{
    public class FilesControllerTests
    {
        [Fact]
        public async Task UploadImage_ReturnsBadRequest_WhenFileIsNull()
        {
            var mockEnvironment = new Mock<IWebHostEnvironment>();
            var controller = new FilesController(mockEnvironment.Object);

            var result = await controller.UploadImage(null!);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Nie wybrano pliku.", badRequestResult.Value);
        }

        [Fact]
        public async Task UploadImage_ReturnsBadRequest_WhenFileIsEmpty()
        {
            var mockEnvironment = new Mock<IWebHostEnvironment>();
            var mockFile = new Mock<IFormFile>();

            mockFile.Setup(f => f.Length).Returns(0);

            var controller = new FilesController(mockEnvironment.Object);

            var result = await controller.UploadImage(mockFile.Object);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Nie wybrano pliku.", badRequestResult.Value);
        }
    }
}
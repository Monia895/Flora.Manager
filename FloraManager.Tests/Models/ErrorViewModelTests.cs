using FloraManager.Models;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class ErrorViewModelTests
    {
        [Fact]
        public void ShowRequestId_ShouldBeTrue_WhenRequestIdIsNotNull()
        {
            // Arrange
            var model = new ErrorViewModel { RequestId = "12345" };

            // Act & Assert
            Assert.True(model.ShowRequestId);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ShowRequestId_ShouldBeFalse_WhenRequestIdIsNullOrEmpty(string invalidRequestId)
        {
            var model = new ErrorViewModel { RequestId = invalidRequestId };
            Assert.False(model.ShowRequestId);
        }
    }
}
using FloraManager.Models;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class CareProductTests
    {
        [Fact]
        public void CareProduct_UponCreation_ShouldBeActiveByDefault()
        {
            var product = new CareProduct();
            Assert.True(product.IsActive);
        }
    }
}
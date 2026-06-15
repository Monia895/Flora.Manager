using FloraManager.Models;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class TaskProductTests
    {
        [Fact]
        public void TaskProduct_CanBeInstantiated_WithoutExceptions()
        {
            
            var taskProduct = new TaskProduct
            {
                CareTaskId = 1,
                CareProductId = 2,
                Quantity = 50.5m,
                Unit = "ml",
                Cost = 15.99m
            };

            Assert.Equal(1, taskProduct.CareTaskId);
            Assert.Equal(15.99m, taskProduct.Cost);
        }
    }
}
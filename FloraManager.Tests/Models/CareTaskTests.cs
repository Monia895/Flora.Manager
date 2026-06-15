using FloraManager.Models;
using System;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class CareTaskTests
    {
        [Fact]
        public void CareTask_UponCreation_ShouldHaveDefaultStatusPlanned()
        {
            var task = new CareTask();
            Assert.Equal(FloraManager.Models.TaskStatus.Planned, task.Status);
        }

        [Fact]
        public void CareTask_UponCreation_ShouldSetCreatedDateToUtcNow()
        {
            var task = new CareTask();
            var timeDifference = DateTime.UtcNow - task.CreatedDate;
            Assert.True(timeDifference.TotalSeconds < 2, "CreatedDate powinno być ustawione na obecny czas w momencie tworzenia obiektu.");
        }

        [Fact]
        public void CareTask_TaskProducts_ShouldBeInitializedAsEmptyCollection()
        {
            var task = new CareTask();
            Assert.NotNull(task.TaskProducts);
            Assert.Empty(task.TaskProducts);
        }
    }
}
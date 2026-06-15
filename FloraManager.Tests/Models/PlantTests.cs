using FloraManager.Models;
using System;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class PlantTests
    {
        [Fact]
        public void Plant_UponCreation_ShouldBeActiveByDefault()
        {
            var plant = new Plant();
            Assert.True(plant.IsActive);
        }

        [Fact]
        public void Plant_UponCreation_ShouldSetAddedDateToUtcNow()
        {
            var plant = new Plant();
            var timeDifference = DateTime.UtcNow - plant.AddedDate;

            Assert.True(timeDifference.TotalSeconds < 2, "Data dodania powinna być aktualnym czasem UTC.");
        }

        [Fact]
        public void Plant_Collections_ShouldBeInitializedAsEmpty()
        {
            var plant = new Plant();
            Assert.NotNull(plant.CareTasks);
            Assert.Empty(plant.CareTasks);

            Assert.NotNull(plant.ObservationNotes);
            Assert.Empty(plant.ObservationNotes);
        }
    }
}
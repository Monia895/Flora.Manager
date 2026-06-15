using FloraManager.Models;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class PlantSpeciesTests
    {
        [Fact]
        public void PlantSpecies_UponCreation_NameShouldNotBeNull()
        {
            var species = new PlantSpecies();

            Assert.NotNull(species.Name);
            Assert.Equal(string.Empty, species.Name);
        }
    }
}
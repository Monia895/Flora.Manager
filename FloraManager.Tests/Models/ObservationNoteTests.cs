using FloraManager.Models;
using System;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class ObservationNoteTests
    {
        [Fact]
        public void ObservationNote_UponCreation_ShouldSetCreatedDateToUtcNow()
        {
            var note = new ObservationNote();
            var timeDifference = DateTime.UtcNow - note.CreatedDate;
            Assert.True(timeDifference.TotalSeconds < 2, "CreatedDate powinno być ustawione na obecny czas (UTC).");
        }

        [Fact]
        public void ObservationNote_UponCreation_ShouldHaveDefaultBooleanValuesSetToFalse()
        {
            var note = new ObservationNote();
            Assert.False(note.HasNewLeaves);
            Assert.False(note.HasDiseaseSymptoms);
        }
    }
}
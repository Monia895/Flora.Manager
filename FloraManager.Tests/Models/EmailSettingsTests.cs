using FloraManager.Models;
using Xunit;

namespace FloraManager.Tests.Models
{
    public class EmailSettingsTests
    {
        [Fact]
        public void EmailSettings_UponCreation_StringsShouldNotBeNull()
        {
            var settings = new EmailSettings();
            Assert.NotNull(settings.SmtpHost);
            Assert.Equal(string.Empty, settings.SmtpHost);

            Assert.NotNull(settings.SenderEmail);
            Assert.Equal(string.Empty, settings.SenderEmail);
        }
    }
}
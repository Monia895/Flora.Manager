using FloraManager.Data;
using FloraManager.Models;
using FloraManager.Services.Reports;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using QuestPDF.Fluent;

namespace FloraManager.Services
{
    public class UpcomingTasksReportBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<UpcomingTasksReportBackgroundService> _logger;

        public UpcomingTasksReportBackgroundService(
            IServiceProvider serviceProvider,
            IOptions<EmailSettings> emailSettings,
            ILogger<UpcomingTasksReportBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = DateTime.Today.AddDays(1).AddHours(8); // jutro o 8:00
                var delay = nextRun - now;

                _logger.LogInformation("Następny raport zostanie wysłany o: {nextRun}", nextRun);

                await Task.Delay(delay, stoppingToken);

                await GenerateAndSendReportAsync();
            }
        }

        private async Task GenerateAndSendReportAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var tomorrow = DateTime.Today.AddDays(1);
                var tasks = await context.CareTasks
                    .Include(t => t.Plant)
                    .Include(t => t.AssignedTo)
                    .Where(t => t.ScheduledDate.Date == tomorrow &&
                                t.Status == FloraManager.Models.TaskStatus.Planned)
                    .ToListAsync();

                var pdf = Document.Create(container =>
                    new UpcomingTasksReport(tasks, tomorrow).Compose(container))
                    .GeneratePdf();

                await SendEmailAsync(pdf, tomorrow);

                _logger.LogInformation("Raport PDF wysłany pomyślnie dla daty: {date}", tomorrow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas generowania/wysyłania raportu");
            }
        }

        private async Task SendEmailAsync(byte[] pdf, DateTime date)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("FloraManager", _emailSettings.SenderEmail));
            message.To.Add(new MailboxAddress("Właściciel", _emailSettings.RecipientEmail));
            message.Subject = $"Raport zadań pielęgnacyjnych na {date:dd.MM.yyyy}";

            var builder = new BodyBuilder
            {
                TextBody = $"W załączniku raport zadań pielęgnacyjnych na {date:dd.MM.yyyy}."
            };

            builder.Attachments.Add($"raport-{date:yyyy-MM-dd}.pdf", pdf,
                new MimeKit.ContentType("application", "pdf"));

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort,
                MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.SenderPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}

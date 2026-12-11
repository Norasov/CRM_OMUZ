using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Email;

public class EmailSenderWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EmailSenderWorker> logger,
    IOptions<EmailSettings> settings) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<EmailSenderWorker> _logger = logger;
    private readonly EmailSettings _settings = settings.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EmailSenderWorker оғоз шуд (ҳар {Seconds} сония)", _settings.WorkerIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendPendingAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "EmailSenderWorker: хато");
            }

            await Task.Delay(TimeSpan.FromSeconds(_settings.WorkerIntervalSeconds), stoppingToken);
        }
    }

    private async Task SendPendingAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var pending = await context.EmailMessages
            .Where(e => !e.IsSent && e.Attempts < _settings.MaxAttempts)
            .OrderBy(e => e.Id)
            .Take(20)
            .ToListAsync(ct);

        if (pending.Count == 0)
            return;

        foreach (var email in pending)
        {
            email.Attempts++;
            try
            {
                await sender.SendAsync(email.To, email.Subject, email.Body, ct);
                email.IsSent = true;
                email.SentAt = DateTime.UtcNow;
                email.LastError = null;
                _logger.LogInformation("📧 Мактуб ба почта фиристода шуд: {To} — «{Subject}»", email.To, email.Subject);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                email.LastError = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;
                _logger.LogWarning("📧 Мактуб ба {To} нарафт (кӯшиши {Attempt}): {Error}", email.To, email.Attempts, ex.Message);
            }
        }

        await context.SaveChangesAsync(ct);
    }
}

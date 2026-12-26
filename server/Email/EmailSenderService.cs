using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace Server.Email;

public class BrevoOptions
{
    public string ApiKey { get; set; } = "";
    public string SenderEmail { get; set; } = "";
    public string SenderName { get; set; } = "Users";
}

public class EmailSenderService(
    EmailQueue queue,
    IHttpClientFactory httpFactory,
    IOptions<BrevoOptions> options,
    ILogger<EmailSenderService> logger) : BackgroundService
{
    private readonly BrevoOptions _options = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SendAsync(message, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Не удалось отправить письмо на {To}", message.To);
            }
        }
    }

    private async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
        {
            logger.LogWarning("Brevo не настроен. Письмо для {To}: {Subject}\n{Html}", message.To, message.Subject, message.Html);
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email")
        {
            Content = JsonContent.Create(new
            {
                sender = new { email = _options.SenderEmail, name = _options.SenderName },
                to = new[] { new { email = message.To, name = message.ToName } },
                subject = message.Subject,
                htmlContent = message.Html,
            }),
        };
        request.Headers.Add("api-key", _options.ApiKey);

        using var http = httpFactory.CreateClient();
        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogError("Brevo ответил {Status} при отправке на {To}: {Body}", (int)response.StatusCode, message.To, body);
            return;
        }

        logger.LogInformation("Письмо отправлено на {To}", message.To);
    }
}

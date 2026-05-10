using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using SolarPanelControler.Data;

namespace SolarPanelControler.Servicies;

/// <summary>
/// Service class that operates with Send Grid.
/// </summary>
public class EmailService
{
    private string _apikey;
    private ILogger _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="EmailService"/> class.
    /// </summary>
    public EmailService()
    {
        _logger = Logger.Instance;
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _logger.LogInformation("Loading configuration...");
        _apikey = Environment.GetEnvironmentVariable("API_KEY");
        _logger.LogInformation($"Loaded api key: {_apikey}");
    }

    /// <summary>
    /// Sends email to admin with warning that the solar plant was shut down because of bas weather. 
    /// </summary>
    /// <param name="sender">A Email address object containing address from which was email send.</param>
    /// <param name="receiver">A Email address object containing address on which was email send.</param>
    /// <param name="meteoData">A Meteorological Data object containing actual weather situation data to put them in to body of email.</param>
    public async Task SendSolarWarningEmail(EmailAddress sender, EmailAddress receiver, MeteorologicalData meteoData)
    {
        _logger.LogInformation($"Initializing solar warning email...");
        var msgContent = $"výtr: {meteoData.Wind} m/s a teplota: {meteoData.Temperature} C";
        var subject = "Kvůli špatnému počasí byla elektrárna otočena";
        var msg = InitializeMessage(sender, receiver, subject, msgContent);
        await Send(msg);
    }

    private async Task Send(SendGridMessage msg)
    {
        var client = new SendGridClient(_apikey);
        _logger.LogInformation($"Initialized new SendGridClient with apikey: {_apikey}");
        Response response = null;
        try
        {
            _logger.LogInformation($"Sending...");
            response = await client.SendEmailAsync(msg);
        }
        catch (Exception e)
        {
            _logger.LogError($"Error in sending solar warning email message: {e.Message}");
        }

        if (response != null)
        {
            LogResult(response);
        }
    }

    private SendGridMessage InitializeMessage(EmailAddress sender, EmailAddress receiver, string subject,
        string msgContent)
    {
        var msg = new SendGridMessage()
        {
            From = sender,
            Subject = subject,
            PlainTextContent = msgContent,
            HtmlContent = "<strong>" + msgContent + "</strong>"
        };
        msg.AddTo(receiver);
        _logger.LogInformation(
            $"Message initialized with sender: {sender.Email}, receiver: {receiver.Email}, subject: {subject}, content: {msgContent}");
        return msg;
    }

    private void LogResult(Response response)
    {
        _logger.LogWarning(response.IsSuccessStatusCode
            ? $"Email was successfully sent"
            : $"Email wasn't successfully sent");
    }
}
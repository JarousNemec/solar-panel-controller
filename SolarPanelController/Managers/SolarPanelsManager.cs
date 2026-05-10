using System;
using Microsoft.Extensions.Logging;
using SendGrid.Helpers.Mail;
using SolarPanelControler.Data;
using SolarPanelControler.Servicies;

namespace SolarPanelControler.Managers;

/// <summary>
/// Class that makes operations around <see cref="SolarPanelsStatus"/> object.
/// </summary>
public class SolarPanelsManager
{
    private StorageTableService _tableService;
    private EmailService _emailService;
    private int _acceptedInterval;
    private double _windSpeedLimit;
    private double _safeSpeedLimit;
    private static DateTime DEFAULT_DATETIME = new DateTime(1, 1, 1, 1, 1, 1, 1);
    private DateTime _firstWarning = DEFAULT_DATETIME;
    private ILogger _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="SolarPanelsManager"/> class.
    /// </summary>
    public SolarPanelsManager()
    {
        _logger = Logger.Instance;
        _tableService = new StorageTableService();
        _emailService = new EmailService();
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _acceptedInterval = int.Parse(Environment.GetEnvironmentVariable("ACCEPTED_INTERVAL") ?? "10");
        _logger.LogInformation($"Loaded accepted high wind speed interval: {_acceptedInterval} minutes");
        _windSpeedLimit = double.Parse(Environment.GetEnvironmentVariable("WIND_SPEED_LIMIT") ?? "19,5");
        _logger.LogInformation($"Loaded wind speed limit: {_windSpeedLimit} m/s");
        _safeSpeedLimit = double.Parse(Environment.GetEnvironmentVariable("SAFE_WIND_SPEED_LIMIT") ?? "13");
        _logger.LogInformation($"Loaded safe speed limit: {_safeSpeedLimit} m/s");
    }

    /// <summary>
    /// Turns solar panels on or off.
    /// </summary>
    /// <param name="actualStatus">A Bool containing actual status.</param>
    public void SetSolarPanelStatus(bool actualStatus)
    {
        _logger.LogInformation($"Setting solar status to: {!actualStatus}");
        _tableService.SetOrReplaceValue<SolarPanelsStatus>(CreateStatusObjectForActualization(actualStatus), "Status");
    }

    private SolarPanelsStatus CreateStatusObjectForActualization(bool actualStatus)
    {
        return new SolarPanelsStatus()
        {
            PartitionKey = "",
            RowKey = "",
            State = !actualStatus
        };
    }

    /// <summary>
    /// Reads solar panels status from storage table.
    /// </summary>
    /// <returns>A Bool containing information that panels are on or off.</returns>
    public bool GetSolarPanelStatus()
    {
        var status = _tableService.ReadSpecifyValue<SolarPanelsStatus>("Status", "", "");
        _logger.LogInformation($"Got status value: {status.State}");
        return status.State;
    }

    /// <summary>
    /// Checks if the actual wind speed isn't dangerous and if it is shutdown the solar plant. 
    /// </summary>
    /// <param name="data">A MeteorologicalData object containing state of actual weather.</param>
    public void CheckWeather(MeteorologicalData data)
    {
        if (data.Wind > _windSpeedLimit)
        {
            _logger.LogWarning($"Wind speed is over limit started interval to shutdown");
            if (_firstWarning == DEFAULT_DATETIME)
            {
                _firstWarning = DateTime.Now;
                return;
            }

            if ((DateTime.Now.Ticks - _firstWarning.Ticks) >= _acceptedInterval*TimeSpan.TicksPerMinute)
            {
                _logger.LogWarning($"Shutdown mechanism...");
                _tableService.SetOrReplaceValue<SolarPanelsStatus>(CreateStatusObjectForActualization(false), "Status");
                _emailService.SendSolarWarningEmail(new EmailAddress("jarous.nemec@gmail.com", "Operator"),
                    new EmailAddress("jarous.nemec@gmail.com", "User"), data);
                _firstWarning = DEFAULT_DATETIME;
            }
        }

        if (data.Wind < _safeSpeedLimit)
        {
            _logger.LogWarning($"Wind speed is under safe limit reset shutdown interval");
            _firstWarning = DEFAULT_DATETIME;
        }
    }
}
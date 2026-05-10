using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;
using SolarPanelControler.Managers;

namespace SolarPanelControler;

/// <summary>
/// Class that provides communication between IoT device and Azure.
/// </summary>
public static class ControllerEndpoint
{
    private static bool _initialized;
    private static MeteorologicalManager _meteorologicalManager;

    private static SolarPanelsManager _solarPanelsManager;
    private static bool _wGuard;

    /// <summary>
    /// Runs task that will served the IoT device.
    /// </summary>
    /// <param name="req">A HttpRequest containing data about http communication.</param>
    /// <param name="log">A ILogger containing instance of logger that was taken in azure.</param>
    /// <returns>Returns current solar panels status.</returns>
    [FunctionName("ControllerEndpoint")]
    public static async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)]
        HttpRequest req, ILogger log)
    {
        SetCulture();

        Logger.Instance = log;
        if (!_initialized)
        {
            Init();
            _initialized = true;
        }

        string wind = req.Query["w"];
        string temperature = req.Query["t"];
        wind = CheckParametersFormat(wind, ref temperature);

        double w;
        double t = 0;

        if (double.TryParse(wind, out w) && double.TryParse(temperature, out t))
        {
            _meteorologicalManager.AddMeteorologicalDataToTable(w, t);
        }

        if (_wGuard && _solarPanelsManager.GetSolarPanelStatus())
        {
            _solarPanelsManager.CheckWeather(new MeteorologicalData(w, t));
        }

        return new OkObjectResult(_solarPanelsManager.GetSolarPanelStatus().ToString());
    }

    private static string CheckParametersFormat(string wind, ref string temperature)
    {
        wind = wind.Replace(',', '.');
        temperature = temperature.Replace(',', '.');
        return wind;
    }

    private static void SetCulture()
    {
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
        var currentCulture = Thread.CurrentThread.CurrentCulture.Name;
        var ci = new CultureInfo(currentCulture)
        {
            NumberFormat = { NumberDecimalSeparator = "." },
            DateTimeFormat = { DateSeparator = "." }
        };
        Thread.CurrentThread.CurrentCulture = ci;
        Thread.CurrentThread.CurrentUICulture = ci;
    }

    private static void Init()
    {
        _meteorologicalManager = new MeteorologicalManager();
        _solarPanelsManager = new SolarPanelsManager();
        _wGuard = bool.Parse(Environment.GetEnvironmentVariable("GUARD") ?? "false");
        Logger.Instance.LogInformation($"Loaded guard status: {_wGuard}");
    }
}
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Managers;
using SolarPanelControler.Data;

namespace SolarPanelControler;

/// <summary>
/// Class that provides communication between User and Azure. 
/// </summary>
public static class ControllerUi
{
    private static ControllerUiManager _uiManager;
    private static SolarPanelsManager _spManager;
    private static MeteorologicalManager _manager;
    private static AuthorizationManager _authManager;
    private static bool _initialized;

    /// <summary>
    /// Runs task that will serve the user through ui.
    /// </summary>
    /// <param name="req">A HttpRequest containing data about http communication.</param>
    /// <param name="log">A ILogger containing instance of logger that was taken in azure.</param>
    /// <returns>Returns processed html ui to the user.</returns>
    [FunctionName("ControllerUi")]
    public static async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)]
        HttpRequest req, ILogger log)
    {
        SetCulture();

        Logger.Instance = log;
        ContentResult res;
        try
        {
            if (!_initialized)
            {
                Init();
                _initialized = true;
            }

            var status = _spManager.GetSolarPanelStatus();
            var data = _manager.GetLastMeteorologicalData();
            if (req.Method == HttpMethods.Post)
            {
                if (_authManager.Authorize(req.Form["code"]))
                {
                    _spManager.SetSolarPanelStatus(status);
                    status = !status;
                }
            }

            var page = _uiManager.GeneratePage(data, status);


            res = new ContentResult
            {
                Content = page.Content,
                ContentType = "text/html; charset=UTF-8",
                StatusCode = 200,
            };
        }
        catch (Exception e)
        {
            res = new ContentResult
            {
                Content = "error: " + e.Message,
                ContentType = "text/html; charset=UTF-8",
                StatusCode = 200,
            };
        }

        return res;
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
        _spManager = new SolarPanelsManager();
        _manager = new MeteorologicalManager();
        _authManager = new AuthorizationManager();
        _uiManager = new ControllerUiManager();
    }
}
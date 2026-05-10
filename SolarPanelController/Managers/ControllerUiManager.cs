using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;
using SolarPanelControler.Servicies;

namespace SolarPanelControler.Managers;

/// <summary>
/// Class that makes operations around <see cref="ControllerUiPage"/> object.
/// </summary>
public class ControllerUiManager
{
    private string _styles;
    private string _template;
    private readonly BlobStorageService _blobStorageService;
    private ControllerUiPage _page;
    private ILogger _logger;
    private double _timeZone = 0;

    /// <summary>
    /// Initializes a new instance of <see cref="ControllerUiManager"/>.
    /// </summary>
    public ControllerUiManager()
    {
        _logger = Logger.Instance;
        _blobStorageService = new BlobStorageService();
        DownloadResources();
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _timeZone = double.Parse(Environment.GetEnvironmentVariable("TIME_ZONE") ?? "0");
        _logger.LogInformation($"Loaded time zone: {_timeZone} hours");
    }
    
    private void DownloadResources()
    {
        _styles = _blobStorageService.DownloadFile("main.css", "solar-panel-controller-ui");
        _template = _blobStorageService.DownloadFile("index.html", "solar-panel-controller-ui");
        _logger.LogInformation($"Resources downloaded");
    }

    /// <summary>
    /// Generates html content for controller ui page.
    /// </summary>
    /// <param name="lastRecord">MeteorologicalData object containing data about last meteorological record for the table on the html page.</param>
    /// <param name="status">Bool that containing information if solar panels are on or off.</param>
    /// <returns>Controller ui page with all information in html content.</returns>
    public ControllerUiPage GeneratePage(MeteorologicalData lastRecord, bool status)
    {
        _page = new ControllerUiPage(_template);
        _logger.LogInformation($"Generating html page...");
        InitializePageValues(lastRecord, status);
        _page.Content = InsertValuesToContent(_page.Values, _page.Content);
        _logger.LogWarning($"Html page was generated");
        return _page;
    }

    private void InitializePageValues(MeteorologicalData lastRecord, bool status)
    {
        _logger.LogInformation($"Initializing html page values...");
        var color = status ? "green" : "red";
        var state = status ? "Otáčení povoleno" : "Otáčení blokováno, panely otočeny ve výchozí pozici";
        var command = status ? "Blokovat otáčení" : "Povolit otáčení";
        _page.Values.Add(new PageValue() { Tag = "{{Color}}", Value = color });
        _page.Values.Add(new PageValue() { Tag = "{{State}}", Value = state });
        _page.Values.Add(new PageValue() { Tag = "{{Command}}", Value = command });
        _page.Values.Add(new PageValue() { Tag = "{{Styles}}", Value = _styles });
        string timeValue = "-";
        if (lastRecord != null)
        {
            var date = new DateTime(long.Parse(lastRecord.PartitionKey));
            timeValue = date.AddHours(_timeZone).ToString("dd.MM.yyyy HH:mm:ss");
        }
        
        _page.Values.Add(new PageValue()
            { Tag = "{{Time}}", Value = timeValue });
        _page.Values.Add(new PageValue()
            { Tag = "{{Temperature}}", Value = (lastRecord == null ? "-" : $"{lastRecord.Temperature} °C") });
        _page.Values.Add(new PageValue()
            { Tag = "{{WindSpeed}}", Value = (lastRecord == null ? "-" : $"{lastRecord.Wind} m/s") });
        _logger.LogInformation($"Html values initialized");
    }

    private string InsertValuesToContent(List<PageValue> values, string content)
    {
        _logger.LogInformation($"Inserting values to html code...");
        if (values.Count > 0)
        {
            foreach (var value in values)
            {
                content = content.Replace(value.Tag, value.Value);
            }
        }
        _logger.LogInformation($"Values Inserted");
        return content;
    }
}
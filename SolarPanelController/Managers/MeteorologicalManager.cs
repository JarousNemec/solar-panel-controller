using System;
using System.Collections.Generic;
using Microsoft.Azure.Cosmos.Table;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;
using SolarPanelControler.Servicies;

namespace SolarPanelControler.Managers;

/// <summary>
/// Class that makes operations around <see cref="MeteorologicalData"/> object.
/// </summary>
public class MeteorologicalManager
{
    private DateTime _lastSave;
    private StorageTableService _tableService;
    private int _saveInterval;
    private ILogger _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="MeteorologicalManager"/>.
    /// </summary>
    public MeteorologicalManager()
    {
        _logger = Logger.Instance;
        _lastSave = new DateTime(2001, 1, 1, 1, 1, 1);
        _tableService = new StorageTableService();
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _saveInterval = int.Parse(Environment.GetEnvironmentVariable("SAVE_INTERVAL") ?? "15");
        _logger.LogInformation($"Loaded saving interval: {_saveInterval} minutes");
    }

    /// <summary>
    /// Creates and adds new <see cref="MeteorologicalData"/> object to storage table.
    /// </summary>
    /// <param name="wind">A Double containing information about current wind speed value.</param>
    /// <param name="temperature">A Double containing information about current temperature value.</param>
    public void AddMeteorologicalDataToTable(double wind, double temperature)
    {
        if ((DateTime.Now.Ticks - _lastSave.Ticks) >= _saveInterval*TimeSpan.TicksPerMinute)
        {
            var data = CreateMeteorologicalDataObject(wind, temperature);
            _logger.LogInformation($"Saving weather data: {data} to storage table");
            _tableService.AddValue<MeteorologicalData>(data, "MeteorologicalData");
            _lastSave = DateTime.Now;
        }
    }

    private MeteorologicalData CreateMeteorologicalDataObject(double wind, double temperature)
    {
        var data = new MeteorologicalData()
        {
            PartitionKey = DateTime.Now.Ticks.ToString(),
            RowKey = "1",
            Timestamp = DateTime.Now,
            Wind = wind,
            Temperature = temperature
        };
        return data;
    }

    /// <summary>
    /// Calls to storage table and returns last meteorological record.
    /// </summary>
    /// <returns>The returned <see cref="MeteorologicalData"/> object containing last recorded wind speed and temperature.</returns>
    public MeteorologicalData GetLastMeteorologicalData()
    {
        _logger.LogInformation($"Getting last weather record...");
        var filterValue = ConvertToTimestampFormat(GetDateTimeBefore(new TimeSpan(2, 0, 0)));
        var filter = _tableService.GenerateFilterCondition("Timestamp", QueryComparisons.GreaterThan, "datetime",
            filterValue);
        _logger.LogInformation($"Created filter condition: {filter}");
        var data = _tableService.ReadWithFilter<MeteorologicalData>("MeteorologicalData", filter);
        var lastRecord = ChooseLastRecord(data);
        _logger.LogInformation($"Got and returning last weather record: {lastRecord}");
        return lastRecord;
    }

    private MeteorologicalData ChooseLastRecord(List<MeteorologicalData> data)
    {
        var lastRecordTime = new DateTime(1, 1, 1, 0, 0, 0, 0);
        MeteorologicalData lastRecord = null;
        foreach (var item in data)
        {
            var itemTime = new DateTime(long.Parse(item.PartitionKey));
            if (itemTime > lastRecordTime)
            {
                lastRecord = item;
                lastRecordTime = itemTime;
            }
        }

        return lastRecord;
    }

    private DateTime GetDateTimeBefore(TimeSpan different)
    {
        var before = DateTime.UtcNow.Ticks - different.Ticks;
        var timeBefore = new DateTime(before);
        return timeBefore;
    }

    private string ConvertToTimestampFormat(DateTime value)
    {
        return value.ToString("yyyy-MM-dd'T'HH:mm:ss.'000Z'");
    }
}
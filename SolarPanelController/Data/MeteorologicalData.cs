using System;
using Microsoft.Azure.Cosmos.Table;

namespace SolarPanelControler.Data;

/// <summary>
/// Represents meteorological data as wind and temperature.
/// </summary>
public class MeteorologicalData : TableEntity
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="MeteorologicalData"/> class.
    /// </summary>
    public MeteorologicalData()
    {
    }

    /// <summary>
    /// Gets value of wind speed value.
    /// </summary>
    /// <value>A double value containing wind speed value.</value>
    public double Wind { get; set; }

    /// <summary>
    /// Gets value of temperature.
    /// </summary>
    /// <value>A double value containing temperature value.</value>
    public double Temperature { get; set; }

    /// <summary>
    /// Initializes a new instance of <see cref="MeteorologicalData"/> class.
    /// </summary>
    /// <param name="wind">Double that represents the wind speed value of this object.</param>
    /// <param name="temperature">Double that represents the temperature value of this object.</param>
    public MeteorologicalData(double wind, double temperature)
    {
        Wind = wind;
        Temperature = temperature;
    }

    /// <summary>
    /// Returns the basic information about this class.
    /// </summary>
    /// <returns>A string containing basic information about this class.</returns>
    public override string ToString()
    {
        return $"Time:{new DateTime(long.Parse(PartitionKey))}|Wind:{Wind}|Temperature:{Temperature}";
    }
}
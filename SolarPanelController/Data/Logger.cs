using Microsoft.Extensions.Logging;

namespace SolarPanelControler.Data;

/// <summary>
/// Represents logger of azure functions.
/// </summary>
public static class Logger
{
    /// <summary>
    /// Instance of logger which is given by each azure function.
    /// </summary>
    /// <value>A ILogger instance of actual called azure function.</value>
    public static ILogger Instance { get; set; }
}
using Microsoft.Azure.Cosmos.Table;

namespace SolarPanelControler.Data;

/// <summary>
/// Represents rotating status of solar panels.
/// </summary>
public class SolarPanelsStatus : TableEntity
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="SolarPanelsStatus"/> class.
    /// </summary>
    public SolarPanelsStatus()
    {
        
    }
    /// <summary>
    /// Gets information if panels are on or off.
    /// </summary>
    /// <value>A bool containing the information about solar panels rotating status.</value>
    public bool State { get; set; }
    
    /// <summary>
    /// Initializes a new instance of <see cref="SolarPanelsStatus"/> class.
    /// </summary>
    /// <param name="spstate">Bool that represent solar panels status.</param>
    public SolarPanelsStatus(bool spstate)
    {
        State = spstate;
    }
    
    /// <summary>
    /// Returns the solar panels status in string.
    /// </summary>
    /// <returns>A string containing solar panels status inforamation.</returns>
    public override string ToString()
    {
        return State.ToString();
    }
}
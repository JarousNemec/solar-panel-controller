namespace SolarPanelControler.Data;

/// <summary>
/// Represents value for <see cref="ControllerUiPage"/>.
/// </summary>
public class PageValue
{
    /// <summary>
    /// Gets value of the item on html page.
    /// </summary>
    /// <value>A string value containing page value.</value>
    public string Value { get; set; }    
    
    /// <summary>
    /// Gets tag of the item on html page, which will be replaced by Value.
    /// </summary>
    /// <value>A string value containing tag of item on html page.</value>
    public string Tag { get; set; }
}
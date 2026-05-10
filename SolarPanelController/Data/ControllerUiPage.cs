using System.Collections.Generic;

namespace SolarPanelControler.Data;

/// <summary>
/// Represents html page which we used as user interface in our azure functions. 
/// </summary>
public class ControllerUiPage
{
    /// <summary>
    /// Gets html content for user interface.
    /// </summary>
    /// <value>A string contains content of the html page.</value>
    public string Content { get; set; }

    /// <summary>
    /// Gets PageValue objects.
    /// </summary>
    /// <value>A List of PageValue contains values of the html page.</value>
    public List<PageValue> Values;

    /// <summary>
    /// Initializes a new instance of <see cref="ControllerUiPage"/> class. 
    /// </summary>
    /// <param name="content">String which represents html template content and will be set as current content of this object.</param>
    public ControllerUiPage(string content)
    {
        Values = new List<PageValue>();
        Content = content;
    }
}
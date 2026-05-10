using Microsoft.Azure.Cosmos.Table;

namespace SolarPanelControler.Data;

/// <summary>Represents authorization data which are need to switch solar panels status.</summary>
public class AuthorizationData : TableEntity
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="AuthorizationData"/> class.
    /// </summary>
    public AuthorizationData()
    {
    }

    /// <summary>Gets the authorization code.</summary>
    /// <value>A string containing the code, which you need to authorize action.</value>
    public string Code { get; set; }


    /// <summary>
    /// Initializes a new instance of <see cref="AuthorizationData"/> class.
    /// </summary>
    /// <param name="code">String that represents authorization code for initialization this object.</param>
    public AuthorizationData(string code)
    {
        Code = code;
    }

    /// <summary>
    /// Returns the authorization code.
    /// </summary>
    /// <returns>Returns a string contains the authorization code</returns>
    public override string ToString()
    {
        return Code;
    }
}
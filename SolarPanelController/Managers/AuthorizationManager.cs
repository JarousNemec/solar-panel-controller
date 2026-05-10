using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;
using SolarPanelControler.Servicies;

namespace SolarPanelControler.Managers;

/// <summary>
/// Class that solves authorization in this solution and operates with <see cref="AuthorizationData"/> object.
/// </summary>
public class AuthorizationManager
{
    private StorageTableService _tableService;
    private ILogger _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="AuthorizationManager"/> class.
    /// </summary>
    public AuthorizationManager()
    {
        _logger = Logger.Instance;
        _tableService = new StorageTableService();
    }

    /// <summary>
    /// Checks differences between configured authorize code and given by user. 
    /// </summary>
    /// <param name="code">String that represents code which has been given entered by user.</param>
    /// <returns>Bool value which called if code is correct.</returns>
    public bool Authorize(string code)
    {
        _logger.LogInformation($"Authorizing...");
        var authcode = _tableService.ReadSpecifyValue<AuthorizationData>("Authorization", "UserCode", "");
        var result = code == authcode.Code;
        if (result)
        {
            _logger.LogWarning($"Authorized");
        }
        else
        {
            _logger.LogError($"Unauthorized");
        }

        return result;
    }
}
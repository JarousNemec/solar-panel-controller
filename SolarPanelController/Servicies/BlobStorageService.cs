using System;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;

namespace SolarPanelControler.Servicies;

/// <summary>
/// Service class that operates with Blob Storage.
/// </summary>
public class BlobStorageService
{
    private string _connectionstring;
    private ILogger _logger;
    /// <summary>
    /// Initializes a new instance of <see cref="BlobStorageService"/> class.
    /// </summary>
    public BlobStorageService()
    {
        _logger = Logger.Instance;
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _connectionstring = Environment.GetEnvironmentVariable("STORAGE_ACCOUNT_CONNECTION_STRING");
        _logger.LogInformation($"Loaded storage account connection string: {_connectionstring}");
    }
    /// <summary>
    /// Calls to blob storage and downloads required file.
    /// </summary>
    /// <param name="name">A String containing the name of requiring file.</param>
    /// <param name="blobContainerName">A String containing name of blob container in which should be the required file.</param>
    /// <returns>A String containing the content of required file.</returns>
    public string DownloadFile(string name, string blobContainerName)
    {
        string value = string.Empty;
        try
        {
            BlobServiceClient blobServiceClient = new BlobServiceClient(_connectionstring);
            _logger.LogInformation($"Initialized new blob service client with connection string: {_connectionstring}");
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(blobContainerName);
            _logger.LogInformation($"Got container client with container name: {blobContainerName}");
            var blobs = containerClient.GetBlobs();
            _logger.LogInformation($"Got all blobs contained in blob container");
            _logger.LogInformation($"Searching for blob called: {name}");
            foreach (var blob in blobs)
            {
                if (blob.Name == name)
                {
                    BlobClient blobClient = containerClient.GetBlobClient(blob.Name);
                    value = blobClient.DownloadContent().Value.Content.ToString();
                    _logger.LogInformation($"Successfully found blob called: {blobClient.Name}");
                    break;
                }
            }
        }
        catch (Exception e)
        {
            _logger.LogError($"Error in downloading file: {name} from container: {blobContainerName} with message: {e.Message}");
        }

        return value;
    } 
}
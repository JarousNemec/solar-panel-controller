using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Azure.Cosmos.Table;
using Microsoft.Extensions.Logging;
using SolarPanelControler.Data;


namespace SolarPanelControler.Servicies;

/// <summary>
/// Class that operates with Storage Table.
/// </summary>
public class StorageTableService
{
    private string _storagetablename;
    private string _storagetablekey;
    private ILogger _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="StorageTableService"/>.
    /// </summary>
    public StorageTableService()
    {
        _logger = Logger.Instance;
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        _storagetablename = Environment.GetEnvironmentVariable("STORAGETABLENAME");
        _storagetablekey = Environment.GetEnvironmentVariable("STORAGE_TABLE_CONNECTIONKEY");

        _logger.Log(LogLevel.Information, $"Loaded configuration");
        _logger.Log(LogLevel.Information, $"Loaded storage table name : {_storagetablename}");
        _logger.Log(LogLevel.Information, $"Loaded storage table connection key : {_storagetablekey}");
    }

    /// <summary>
    /// Performs Set Or Replace operation in storage table.
    /// </summary>
    /// <param name="data">Data object which will be set or replaced in storage table.</param>
    /// <param name="tableName">A String containing name of storage table.</param>
    /// <typeparam name="T">Type that tells which type are the given data.</typeparam>
    public void SetOrReplaceValue<T>(object data, string tableName) where T : ITableEntity
    {
        _logger.Log(LogLevel.Information, $"Set or Replace value : {(T)data} from table {tableName}");
        Action(tableName, TableOperation.InsertOrReplace((T)data));
    }

    /// <summary>
    /// Performs Add operation in storage table.
    /// </summary>
    /// <param name="data">Data object which will be added in storage table.</param>
    /// <param name="tableName">A String containing name of storage table.</param>
    /// <typeparam name="T">Type that tells which type are the given data.</typeparam>
    public void AddValue<T>(object data, string tableName) where T : ITableEntity
    {
        _logger.Log(LogLevel.Information, $"AddValue : {(T)data} from table {tableName}");
        Action(tableName, TableOperation.Insert((T)data));
    }


    /// <summary>
    /// Performs Read Specify Value operation in storage table.
    /// </summary>
    /// <param name="tableName">A String containing name of storage table.</param>
    /// <param name="partitionKey">A String containing partition key by which will be found the required value.</param>
    /// <param name="rowKey">A String containing row key by which will be found the required value.</param>
    /// <typeparam name="T">Type in to which will be acquired data converted.</typeparam>
    /// <returns>Returns data acquired by the partition and row key, and converted in to given type.</returns>
    public T ReadSpecifyValue<T>(string tableName, string partitionKey, string rowKey) where T : ITableEntity
    {
        _logger.Log(LogLevel.Information,
            $"Read specify value with partitionKey: {partitionKey} and rowkey: {rowKey} from table {tableName}");
        var tableResult = Action(tableName, TableOperation.Retrieve<T>(partitionKey, rowKey));
        return (T)tableResult.Result;
    }

    private TableResult Action(string tableName, TableOperation operation)
    {
        _logger.LogInformation($"Executing {operation.OperationType} in table {tableName}");
        _logger.LogInformation($"StorageTableName : {_storagetablename} | StorageTableConnKey : {_storagetablekey}");
        var storageAccount = new CloudStorageAccount(new StorageCredentials(_storagetablename, _storagetablekey), true);
        var table = storageAccount.CreateCloudTableClient().GetTableReference(tableName);
        _logger.LogInformation($"Successfully get table {table.Name}");
        TableResult result = null;
        try
        {
            result = table.Execute(operation);
            _logger.LogInformation($"Has got result of the operation {result.Result}");
        }
        catch (Exception e)
        {
            _logger.LogCritical("Error while operating with storage table: " + e.Message);
        }

        return result;
    }

    /// <summary>
    /// Performs Read with Filter operation in storage table.
    /// </summary>
    /// <param name="tableName">A String containing name of storage table.</param>
    /// <param name="filterCondition">A string containing condition by which will be data acquired.</param>
    /// <typeparam name="T">Type in to which will be acquired data converted.</typeparam>
    /// <returns>Returns data acquired by the filter condition, and converted in to given type.</returns>
    public List<T> ReadWithFilter<T>(string tableName, string filterCondition) where T : ITableEntity, new()
    {
        _logger.LogInformation($"Preparing to read with filterCondition : {filterCondition} from table {tableName}");
        List<T> queryResults = new List<T>();
        var storageAccount = new CloudStorageAccount(new StorageCredentials(_storagetablename, _storagetablekey), true);
        var table = storageAccount.CreateCloudTableClient().GetTableReference(tableName);
        var query = new TableQuery<T>()
        {
            FilterString = filterCondition
        };
        try
        {
            queryResults = table.ExecuteQuery(query).ToList();
            _logger.LogInformation($"Successfully read with filter : {queryResults.Count} count of items");
        }
        catch (Exception e)
        {
            _logger.LogCritical("Error while reading with filter: " + e.Message);
        }

        return queryResults;
    }

    /// <summary>
    /// Generates a storage table query filter condition.
    /// </summary>
    /// <param name="columnName">A String containing name of column for filter condition.</param>
    /// <param name="operation">A String containing name of operation for filter condition.</param>
    /// <param name="dataType">A String containing name of datatype for filter condition.</param>
    /// <param name="value">A String containing value for filter condition.</param>
    /// <returns></returns>
    public string GenerateFilterCondition(string columnName, string operation, string dataType, string value)
    {
        return $"{columnName} {operation} {dataType.ToLower()}'{value}'";
    }
}
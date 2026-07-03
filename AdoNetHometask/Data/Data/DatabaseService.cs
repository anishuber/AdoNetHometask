using Data.CustomExceptions;
using Microsoft.Data.Sqlite;
using System.Data.Common;

namespace Data.Data;

public sealed class DatabaseService : IDisposable
{
    public const string ConnectionString = "Data Source=CarProduction.db;Mode=ReadWriteCreate;Cache=Shared";
    private readonly SqliteConnection connection;

    public DatabaseService()
    {
        this.connection = new SqliteConnection(ConnectionString);
        this.connection.Open();
    }

    public async Task CreateTables()
    {
        string createManufacturer = Properties.Resources.CreateTableManufacturer;
        string createCar = Properties.Resources.CreateTableCar;
        await ExecuteScript(this.connection, new string[] { createManufacturer, createCar });
    }

    public async Task InitializeTables()
    {
        var cars = Properties.Resources.CarData.Split('|');
        var manufacturers = Properties.Resources.ManufacturerData.Split('|');

        await ExecuteScript(
            this.connection,
            new string[]
            {
                $"DELETE FROM Car;",
                $"DELETE FROM Manufacturer;",
            });

        for (int i = 0; i < Math.Min(cars.Length, manufacturers.Length); i++)
        {
            await ExecuteScript(
                this.connection, 
                new string[] {
                    $"INSERT INTO Manufacturer(Id,Name,Address,IsAChildCompany) VALUES{manufacturers[i]};",
                    $"INSERT INTO Car(VanId,ManufacturerId,Model,PlateNumber,CarType) VALUES{cars[i]};"});
        }
    }

    public async Task<T> ExecuteScalar<T>(string commandText, Dictionary<string, object?>? parameters = null)
    {
        using var command = this.connection.CreateCommand();
        command.CommandText = commandText;

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                DbParameter param = command.CreateParameter();
                param.ParameterName = parameter.Key;
                param.Value = parameter.Value ?? DBNull.Value;
                command.Parameters.Add(param);
            }
        }

        object? result = await command.ExecuteScalarAsync();
        return result is not null ? (T)result : throw new SqlScriptException($"SQL statement failed: {command.CommandText}.");
    }

    public async Task<int> ExecuteNonQuery(string commandText, Dictionary<string, object?>? parameters = null)
    {
        using var command = this.connection.CreateCommand();
        command.CommandText = commandText;

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                DbParameter param = command.CreateParameter();
                param.ParameterName = parameter.Key;
                param.Value = parameter.Value ?? DBNull.Value;
                command.Parameters.Add(param);
            }
        }

        return await command.ExecuteNonQueryAsync();
    }

    public async Task<List<T>> ExecuteReader<T>(string commandText, Func<DbDataReader, T> entityConverter, Dictionary<string, object?>? parameters = null)
    {
        var results = new List<T>();

        using var command = this.connection.CreateCommand();
        command.CommandText = commandText;

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                DbParameter param = command.CreateParameter();
                param.ParameterName = parameter.Key;
                param.Value = parameter.Value ?? DBNull.Value;
                command.Parameters.Add(param);
            }
        }

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(entityConverter.Invoke(reader));
        }

        return results;
    }

    public void Dispose()
    {
        this.connection.Dispose();
    }

    private static async Task ExecuteScript(SqliteConnection connection, string[] scripts)
    {
        using var transaction = await connection.BeginTransactionAsync();

        try
        {
            foreach (var script in scripts)
            {
                using var command = connection.CreateCommand();
                command.CommandText = script;
                _ = await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new SqlScriptException(ex.Message, ex);
        }
    }
}

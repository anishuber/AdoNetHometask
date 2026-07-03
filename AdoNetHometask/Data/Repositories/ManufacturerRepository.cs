using Data.Data;
using Data.Entities;
using Data.Interfaces;
using System.Data.Common;

namespace Data.Repositories;

public class ManufacturerRepository : IManufacturerRepository
{
    public async Task<int> AddAsync(Manufacturer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        const string command = """
            INSERT INTO Manufacturer
            (
                Name,
                Address,
                IsAChildCompany
            )
            VALUES
            (
                @Name,
                @Address,
                @IsAChildCompany
            );
            """;

        using var dbService = new DatabaseService();

        return await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@Name"] = entity.Name,
                ["@Address"] = entity.Address,
                ["@IsAChildCompany"] = entity.IsAChildCompany
            });
    }

    public Task DeleteAsync(Manufacturer entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return this.DeleteByIdAsync(entity.Id);
    }

    public async Task DeleteByIdAsync(int id)
    {
        const string command = """
            DELETE FROM Manufacturer
            WHERE Id = @Id;
            """;

        using var dbService = new DatabaseService();

        int affectedRows = await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@Id"] = id,
            });

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Manufacturer with ID {id} was not found.");
        }
    }

    public async Task<List<Manufacturer>> GetAllAsync()
    {
        const string command = """
            SELECT
                Id,
                Name,
                Address,
                IsAChildCompany
            FROM Manufacturer
            """;
        using var dbService = new DatabaseService();

        var result = await dbService.ExecuteReader
            (command, 
            GetEntityFromReader);

        return result;
    }

    public async Task<Manufacturer?> GetByIdAsync(int id)
    {
        const string command = """
            SELECT
                Id,
                Name,
                Address,
                IsAChildCompany
            FROM Manufacturer
            WHERE Id = @Id;
            """;
        using var dbService = new DatabaseService();

        var result = await dbService.ExecuteReader(
            command, 
            GetEntityFromReader, 
            new Dictionary<string, object?> { 
                ["@Id"] = id, 
            });

        return result.SingleOrDefault();
    }

    public Manufacturer GetEntityFromReader(DbDataReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        return new Manufacturer
        { 
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Address = reader.GetString(reader.GetOrdinal("Address")),
            IsAChildCompany = reader.GetBoolean(reader.GetOrdinal("IsAChildCompany"))
        };
    }

    public async Task UpdateAsync(Manufacturer entity)
    {
        const string command = """
            UPDATE Manufacturer
            SET
                Id = @Id,
                Name = @Name,
                Address = @Address,
                IsAChildCompany = @IsAChildCompany
            WHERE Id = @Id
            """;

        using var dbService = new DatabaseService();

        int affectedRows = await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@Id"] = entity.Id,
                ["@Name"] = entity.Name,
                ["@Address"] = entity.Address,
                ["@IsAChildCompany"] = entity.IsAChildCompany,
            }
        );

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Manufacturer with ID {entity.Id} was not found.");
        }
    }
}

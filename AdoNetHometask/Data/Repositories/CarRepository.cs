using Data.Data;
using Data.Entities;
using Data.Entities.Enums;
using Data.Interfaces;
using System.Data;
using System.Data.Common;

namespace Data.Repositories;

public class CarRepository : ICarRepository
{
    public async Task<int> AddAsync(Car entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        const string command = """
            INSERT INTO Car
            (
                ManufacturerId,
                Model,
                PlateNumber,
                CarType
            )
            VALUES
            (
                @ManufacturerId,
                @Model,
                @PlateNumber,
                @CarType
            );
            """;

        using var dbService = new DatabaseService();

        return await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@ManufacturerId"] = entity.ManufacturerId,
                ["@Model"] = entity.Model,
                ["@PlateNumber"] = entity.PlateNumber,
                ["@CarType"] = (int)entity.CarType,
            });
    }

    public Task DeleteAsync(Car entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return this.DeleteByIdAsync(entity.VanId);
    }

    public async Task DeleteByIdAsync(int id)
    {
        const string command = """
            DELETE FROM Car
            WHERE VanId = @VanId;
            """;

        using var dbService = new DatabaseService();

        int affectedRows = await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@VanId"] = id,
            });

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Car with ID {id} was not found.");
        }
    }

    public async Task<List<Car>> GetAllAsync()
    {
        const string command = """
            SELECT
                VanId,
                ManufacturerId,
                Model,
                PlateNumber,
                CarType
            FROM Car;
            """;

        using var dbService = new DatabaseService();

        return await dbService.ExecuteReader(
            command, 
            this.GetEntityFromReader);
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        const string command = """
            SELECT
                VanId,
                ManufacturerId,
                Model,
                PlateNumber,
                CarType
            FROM Car
            WHERE VanId = @VanId;
            """;

        using var dbService = new DatabaseService();

        List<Car> result = await dbService.ExecuteReader(
            command,
            this.GetEntityFromReader,
            new Dictionary<string, object?>
            {
                ["@VanId"] = id,
            });

        return result.SingleOrDefault();
    }

    public async Task<List<Car>> GetByManufacturer(int manufacturerId)
    {
        const string command = """
            SELECT
                VanId,
                ManufacturerId,
                Model,
                PlateNumber,
                CarType
            FROM Car
            WHERE ManufacturerId = @ManufacturerId;
            """;

        using var dbService = new DatabaseService();

        var result = await dbService.ExecuteReader(
            command, 
            GetEntityFromReader, 
            new Dictionary<string, object?> 
            {
                ["@ManufacturerId"] = manufacturerId 
            });

        return result;
    }

    public Car GetEntityFromReader(DbDataReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        int carTypeValue = reader.GetInt32(reader.GetOrdinal("CarType"));

        if (!Enum.IsDefined(typeof(CarType), carTypeValue))
        {
            throw new DataException($"Invalid CarType value in the database: {carTypeValue}.");
        }

        return new Car
        {
            VanId = reader.GetInt32(reader.GetOrdinal("VanId")),
            ManufacturerId = reader.GetInt32(reader.GetOrdinal("ManufacturerId")),
            Model = reader.GetString(reader.GetOrdinal("Model")),
            PlateNumber = reader.GetString(reader.GetOrdinal("PlateNumber")),
            CarType = (CarType)carTypeValue,
        };
    }

    public async Task UpdateAsync(Car entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        const string command = """
            UPDATE Car
            SET
                ManufacturerId = @ManufacturerId,
                Model = @Model,
                PlateNumber = @PlateNumber,
                CarType = @CarType
            WHERE VanId = @VanId;
            """;

        using var dbService = new DatabaseService();

        int affectedRows = await dbService.ExecuteNonQuery(
            command,
            new Dictionary<string, object?>
            {
                ["@ManufacturerId"] = entity.ManufacturerId,
                ["@Model"] = entity.Model,
                ["@PlateNumber"] = entity.PlateNumber,
                ["@CarType"] = (int)entity.CarType,
                ["@VanId"] = entity.VanId,
            });

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException($"Car with ID {entity.VanId} was not found.");
        }
    }
}

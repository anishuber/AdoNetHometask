using Data.Data;
using Data.Repositories;
using Infrastructure.Interfaces;
using Infrastructure.Services;

namespace Infrastructure;

public static class DependencyInjection
{
    public static ICarProductionService GetCarProductionService()
    {
        return new CarProductionService(new CarRepository(), new ManufacturerRepository());
    }

    public static async Task InitializeDatabase()
    {
        var dbService = new DatabaseService();
        await dbService.CreateTables();
        await dbService.InitializeTables();
    }
}

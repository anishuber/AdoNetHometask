using Data.Entities;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface ICarProductionService
{
    Task AddCar(CarDto carDto);

    Task AddManufacturer(ManufacturerDto manufacturerDto);

    Task<List<Car>> GetCarsByManufacturer(int manufacturerId);
}

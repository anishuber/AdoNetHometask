using Data.Entities;
using Data.Interfaces;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CarProductionService : ICarProductionService
{
    private readonly ICarRepository carRepository;
    private readonly IManufacturerRepository manufacturerRepository;

    public CarProductionService(ICarRepository carRepository, IManufacturerRepository manufacturerRepository)
    {
        ArgumentNullException.ThrowIfNull(carRepository);
        ArgumentNullException.ThrowIfNull(manufacturerRepository);

        this.carRepository = carRepository;
        this.manufacturerRepository = manufacturerRepository;
    }

    public async Task AddCar(CarDto carDto)
    {
        var existingManufacturer = await this.manufacturerRepository.GetByIdAsync(carDto.ManufacturerId);

        if (existingManufacturer is null)
        {
             throw new ArgumentException($"Manufacturer with id {carDto.ManufacturerId} does not exist.");
        }

        var existingCar = await this.carRepository.GetByIdAsync(carDto.VanId);

        if (existingCar is not null)
        {
            throw new ArgumentException($"Car with id {carDto.VanId} already exists.");
        }

        var car = EntityMapper.MapDtoToCar(carDto);

        await this.carRepository.AddAsync(car);
    }

    public async Task AddManufacturer(ManufacturerDto manufacturerDto)
    {
        var existingManufacturer = await this.manufacturerRepository.GetByIdAsync(manufacturerDto.Id);

        if (existingManufacturer is not null)
        {
            throw new ArgumentException($"Manufacturer with id {manufacturerDto.Id} already exists.");
        }

        var manufacturer = EntityMapper.MapDtoToManufacturer(manufacturerDto);

        await this.manufacturerRepository.AddAsync(manufacturer);
    }

    public async Task<List<Car>> GetCarsByManufacturer(int manufacturerId)
    {
        return await this.carRepository.GetByManufacturer(manufacturerId);
    }
}

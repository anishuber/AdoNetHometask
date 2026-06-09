using Data.Entities;
using Data.Entities.Enums;
using Infrastructure.DTOs;

namespace Infrastructure;

public static class EntityMapper
{
    public static Car MapDtoToCar(CarDto carDto)
    {
        int intType = -1;

        if (!Enum.IsDefined(typeof(CarType), carDto.CarType) &&
            int.TryParse(carDto.CarType, out intType) && !Enum.IsDefined(typeof(CarType), intType))
        {
            throw new ArgumentException($"Car type [{carDto.CarType}] does not exist.");
        }

        return new Car
        {
            VanId = carDto.VanId,
            ManufacturerId = carDto.ManufacturerId,
            Model = carDto.Model,
            PlateNumber = carDto.PlateNumber,
            CarType = intType >= 0 ? (CarType)intType : (CarType)Enum.Parse(typeof(CarType), carDto.CarType)
        };
    }

    public static Manufacturer MapDtoToManufacturer(ManufacturerDto manufacturerDto)
    {
        return new Manufacturer
        {
            Id = manufacturerDto.Id,
            Name = manufacturerDto.Name,
            Address = manufacturerDto.Address,
            IsAChildCompany = manufacturerDto.IsAChildCompany
        };
    }
}

using Infrastructure;
using UI.UI;

namespace UI
{
    internal static class Program
    {
        static async Task Main(string[] args)
        {
            var service = DependencyInjection.GetCarProductionService();
            await DependencyInjection.InitializeDatabase();

            while (true)
            {
                ConsoleMenu.DisplayMenu();
                var option = Console.ReadLine();

                if (string.Equals(option, "0"))
                {
                    break;
                }

                switch (option)
                {
                    case "1":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "11":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "12":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "13":
                        var cars = await service.GetCarsByManufacturer(ConsoleMenu.RequestId());
                        foreach (var car in cars)
                        {
                            Console.WriteLine($"Car [{car.VanId.ToString()}] (Manufacturer: [{car.ManufacturerId}]), {car.Model} {car.PlateNumber} ({car.CarType})");
                        }
                        break;
                    case "21":
                        await service.AddCar(ConsoleMenu.RequestCarData());
                        break;
                    case "22":
                        await service.AddManufacturer(ConsoleMenu.RequestManufacturerData());
                        break;
                    case "31":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "32":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "41":
                        Console.WriteLine("Not supported yet");
                        break;
                    case "42":
                        Console.WriteLine("Not supported yet");
                        break;
                    default:
                        Console.WriteLine("Enter a valid option.");
                        break;
                }
            }
        }
    }
}

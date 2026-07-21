using Microsoft.Extensions.DependencyInjection;

namespace DI;

class Program
{
    static void Main(string[] args)
    {
        // Create a sample order
        var order = new Order
        {
            Id = 123,
            DatePlaced = DateTime.Now,
            TotalPrice = 30f,
        };

        // Configure the IoC (Inversion of Control) container
        var services = new ServiceCollection();
        services.AddScoped<IShippingCalculator, DoubleElevenShippingCalculator>();
        services.AddScoped<IOrderProcessor, OrderProcessor>();

        using var serviceProvider = services.BuildServiceProvider();

        // Retrieve the order processor from the IoC container via the interface
        var orderProcessor = serviceProvider.GetRequiredService<IOrderProcessor>();

        // Process the order
        orderProcessor.Process(order);

        Console.Read();
    }
}

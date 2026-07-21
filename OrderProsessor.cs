namespace DI;

public class OrderProcessor : IOrderProcessor
{
    private readonly IShippingCalculator _shippingCalculator;

    public OrderProcessor(IShippingCalculator shippingCalculator)
    {
        Console.WriteLine("OrderProcessor constructor called.");
        _shippingCalculator = shippingCalculator;
    }

    public void Process(Order order)
    {
        if (order.IsShipped)
            throw new InvalidOperationException("Order has already been shipped and cannot be processed again.");

        order.Shipment = new Shipment
        {
            Cost = _shippingCalculator.CalculateShipping(order),
            ShippingDate = DateTime.Today.AddDays(1)
        };
        order.IsShipped = true;
        Console.WriteLine($"Order #{order.Id} completed and shipped.");
    }
}
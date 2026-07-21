namespace DI;

public class DoubleElevenShippingCalculator : IShippingCalculator
{
    public DoubleElevenShippingCalculator()
    {
        Console.WriteLine("DoubleElevenShippingCalculator constructor called.");
    }

    public float CalculateShipping(Order order)
    {
        return 0f;
    }
}
namespace DI;

public class ShippingCalculator : IShippingCalculator
{
    public float CalculateShipping(Order order)
    {
        if (order.TotalPrice >= 50f)
        {
            return 0;
        }
        return 10f;
    }
}
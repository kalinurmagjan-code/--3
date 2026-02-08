public class PercentageDiscount : IDiscount
{
    public double Apply(double total)
    {
        return total * 0.9;
    }
}

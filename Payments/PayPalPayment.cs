using System;

public class PayPalPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"PayPal төлемі: {amount}");
    }
}

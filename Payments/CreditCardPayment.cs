using System;

public class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Credit Card төлемі: {amount}");
    }
}

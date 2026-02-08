using System;

public class CourierDelivery : IDelivery
{
    public void DeliverOrder(Order order)
    {
        Console.WriteLine("Курьер арқылы жеткізілді");
    }
}

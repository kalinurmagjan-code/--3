using System;

public class SmsNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}

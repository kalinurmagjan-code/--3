using System;

class Program
{
    static void Main()
    {
        Order order = new Order();

        order.AddItem("Телефон", 200000);
        order.AddItem("Құлаққап", 15000);

        order.Payment = new CreditCardPayment();
        order.Delivery = new CourierDelivery();

        IDiscount discount = new PercentageDiscount();
        double total = discount.Apply(order.GetTotalPrice());

        order.Payment.ProcessPayment(total);
        order.Delivery.DeliverOrder(order);

        INotification notification = new EmailNotification();
        notification.SendNotification("Заказ сәтті қабылданды!");
    }
}

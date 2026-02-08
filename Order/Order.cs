using System.Collections.Generic;

public class Order
{
    public List<(string name, double price)> Items = new();
    public IPayment Payment;
    public IDelivery Delivery;

    public void AddItem(string name, double price)
    {
        Items.Add((name, price));
    }

    public double GetTotalPrice()
    {
        double total = 0;
        foreach (var item in Items)
            total += item.price;
        return total;
    }
}

using System.Collections.Generic;

class CafeQueue
{
    private Queue<(string Name, string Item)> orders = new Queue<(string Name, string Item)>();
    
    public int Count => orders.Count;

    public void AddOrder(string name, string item)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Order rejected: name and item cannot be blank.");
            return;
        }
        orders.Enqueue((name.Trim(), item.Trim()));
        Console.WriteLine($"Added: {name.Trim()} - {item.Trim()}");
    }
    public void ServeNext()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders are waiting.");
            return;
        }

        var order = orders.Dequeue();
        Console.WriteLine($"Served: {order.Name} - {order.Item}");
    }

    public void ShowQueue()
    {
        Console.WriteLine($"Orders waiting: {orders.Count}");
        int num = 1;
        foreach (var order in orders)
        {
            Console.WriteLine($" {num}. {order.Name} - {order.Item}");
            num++;
        }
    }
}
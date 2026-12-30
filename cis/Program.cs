CafeQueue cafe = new CafeQueue();

// Add three orders and display the waiting list.

Console.WriteLine(" 1 - add");
cafe.AddOrder("ahmed", "latte");
cafe.AddOrder("Sara", "Tea");
cafe.AddOrder("Omar", "Espresso");
cafe.ShowQueue();

// Serve one order, add a fourth, then display the updated list and count.
Console.WriteLine("\n 2 - Serve");
cafe.ServeNext();
cafe.AddOrder("Mona", "Coffe");
cafe.ShowQueue();

// Serve the remaining orders, then try serving once more from the empty queue.
Console.WriteLine("\n 3 - remaining");
while (cafe.Count > 0)
{
    cafe.ServeNext();
}
cafe.ServeNext();

//Try adding an order with a blank customer name or item.
Console.WriteLine("\n 4 - blank");
cafe.AddOrder("", "mocha");
cafe.AddOrder("Ali", "");
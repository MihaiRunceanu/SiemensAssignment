using Problem2_Siemens;
//2.3
string TheBiggestSpender(List<Order> orders)
{
    string biggestSpender = "";
    double maxAmount = 0;
    foreach (Order order in orders)
    {
        double totalAmount = order.CalculateTotalAmount();
        if (totalAmount > maxAmount)
        {
            maxAmount = totalAmount;
            biggestSpender = order.CustomerName;
        }
    }
    return biggestSpender;
}

//2.4
List<string> TheMostPopularProduct(List<Order> orders)
{
    Dictionary<string, int> productQuantities = new Dictionary<string, int>();
    foreach (Order order in orders)
    {
        foreach (Item item in order.Items)
        {
            if (productQuantities.ContainsKey(item.ProductName))
            {
                productQuantities[item.ProductName] += item.Quantity;
            }
            else
            {
                productQuantities[item.ProductName] = item.Quantity;
            }
        }
    }
    List<string> mostPopularProducts = new List<string>();
    int maxQuantity = 0;
    foreach (var entry in productQuantities)
    {
        if (entry.Value > maxQuantity)
        {
            maxQuantity = entry.Value;
        }
    }
    foreach (var entry in productQuantities)
    {
        if (entry.Value == maxQuantity)
        {
            mostPopularProducts.Add(entry.Key);
        }
    }
    return mostPopularProducts;
}


Item item1 = new Item("Laptop", 2, 1000);
Item item2 = new Item("Phone", 3, 500);
Item item3 = new Item("Tablet", 1, 300);

Order order1 = new Order("Mary");
order1.addItem(item1);
order1.addItem(item3);
order1.addItem(item3);
order1.addItem(item1);
order1.addItem(item1);
Console.WriteLine("Total amount for Mary's order: " + order1.CalculateTotalAmount());

Order order2 = new Order("Lucas");
order2.addItem(item2);
Console.WriteLine("Total amount for Lucas's order: " + order2.CalculateTotalAmount());

Console.WriteLine("The biggest spender is: " + TheBiggestSpender(new List<Order> { order1, order2 }));
Console.WriteLine("The most popular product(s) is/are: " + string.Join(", ", TheMostPopularProduct(new List<Order> { order1, order2 })));
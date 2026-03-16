namespace classtask;

public class Order
{
    public int OrderNumber { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public Order(int orderNumber, string productName, int productQuantity, decimal orderAmount)
    {
        OrderNumber = orderNumber;
        ProductName = productName;
        Quantity = productQuantity;
        TotalAmount = orderAmount;
    }

    public Order(int v, string productName, int productQuantity)
    {
        ProductName = productName;
        Quantity = productQuantity;
    }

    public Order(string productName, decimal orderAmount)
    {
        ProductName = productName;
        TotalAmount = orderAmount;
    }

    public void DisplayInfo()
    {
        System.Console.WriteLine($"OrderNumber : {OrderNumber} \nProductName : {ProductName} \nQuantity : {Quantity}\nTotalAmount : {TotalAmount}");
    }
}

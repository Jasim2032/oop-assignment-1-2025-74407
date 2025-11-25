public class PowerTool : Tool, IBorrowable
{
    public string ToolType { get; set; }
    public double Price { get; private set; }
    public bool Borrowed { get; private set; }


    public PowerTool(string manufacturer, string model, string toolType,
                     string serialNumber, double price, bool borrowed)
        : base(manufacturer, model, serialNumber)
    {
        ValidatePrice(price);
        ToolType = toolType;
        Price = price;
        Borrowed = borrowed;
    }

    public PowerTool(string manufacturer, string model, string toolType)
        : base(manufacturer, model, "UNKNOWN")
    {
        ToolType = toolType;
        Price = 0;
        Borrowed = false;
    }


    public PowerTool(string manufacturer, string model)
        : base(manufacturer, model, "UNKNOWN")
    {
        ToolType = "Undefined";
        Price = 0;
        Borrowed = false;
    }

    public void Borrow()
    {
        if (!Borrowed)
        {
            Borrowed = true;
            Console.WriteLine($"{Model} has been borrowed.");
        }
        else
        {
            Console.WriteLine("Error: This tool is already on loan.");
        }
    }

    public void ReturnTool()
    {
        Borrowed = false;
    }

    public void ChangePrice(double price)
    {
        ValidatePrice(price);
        Price = price;
    }

    public double CheckPrice()
    {
        return Price;
    }

    public bool CheckBorrowed()
    {
        return Borrowed;
    }

    public void Display()
    {
        Console.WriteLine("========== POWER TOOL DETAILS ==========");
        Console.WriteLine($"Manufacturer: {Manufacturer}");
        Console.WriteLine($"Model:        {Model}");
        Console.WriteLine($"Tool Type:    {ToolType}");
        Console.WriteLine($"Serial #:     {SerialNumber}");
        Console.WriteLine($"Price ($):    {Price}");
        Console.WriteLine($"Borrowed:     {Borrowed}");
        Console.WriteLine("========================================\n");
    }
}

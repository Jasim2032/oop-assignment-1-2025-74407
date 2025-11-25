public abstract class Tool
{
    public string Manufacturer { get; set; }
    public string Model { get; set; }
    public string SerialNumber { get; set; }

    protected Tool(string manufacturer, string model, string serialNumber)
    {
        if (string.IsNullOrWhiteSpace(manufacturer) ||
            string.IsNullOrWhiteSpace(model) ||
            string.IsNullOrWhiteSpace(serialNumber))
        {
            throw new ArgumentException("String fields cannot be empty.");
        }

        Manufacturer = manufacturer;
        Model = model;
        SerialNumber = serialNumber;
    }

    protected void ValidatePrice(double price)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");
    }
}

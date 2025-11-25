public class PowerToolDriver
{
    public static void Main(string[] args)
    {
        PowerTool drill = new PowerTool("DeWalt", "DWX123", "Drill", "SN001", 25.00, false);
        PowerTool saw = new PowerTool("Makita", "MK500", "Saw", "SN002", 30.00, false);
        PowerTool sander = new PowerTool("Bosch", "BS200", "Sander");
        PowerTool grinder = new PowerTool("Ryobi", "RY300");


        drill.Display();
        saw.Display();
        sander.Display();
        grinder.Display();

        
        drill.Borrow();
        drill.Borrow(); 

        saw.ChangePrice(45.50);
        Console.WriteLine("Saw price: " + saw.CheckPrice());

        sander.ReturnTool();
        Console.WriteLine("Sander borrowed? " + sander.CheckBorrowed());
    }
}

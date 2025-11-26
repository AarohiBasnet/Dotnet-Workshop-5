public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    // Child-specific method
    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery turned on");
    }

    // Override abstract method
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop Brand: {Brand}, Price: ${Price}");
    }
}
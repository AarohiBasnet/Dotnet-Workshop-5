public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    // Child-specific method
    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera enabled");
    }

    // Override abstract method
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone Brand: {Brand}, Price: ${Price}");
    }
}
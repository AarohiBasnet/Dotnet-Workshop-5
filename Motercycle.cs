public class Motorcycle : Vehicle
{
    public bool HasGear { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Gear: {HasGear}");
    }
}
public class AbstractBike : AbstractVehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("AbstractBike engine started");
    }

    public override void StopEngine()
    {
        Console.WriteLine("AbstractBike engine stopped");
    }
}
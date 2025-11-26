public class AbstractCar : AbstractVehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("AbstractCar engine started");
    }

    public override void StopEngine()
    {
        Console.WriteLine("AbstractCar engine stopped");
    }
}


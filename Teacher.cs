public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // This method cannot be overridden (sealed)
    public void SalaryInfo()
    {
        Console.WriteLine("Salary is confidential.");
    }
}
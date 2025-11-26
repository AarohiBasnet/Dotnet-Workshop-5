//using System.Threading.Tasks;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Task1 b1 = new Task1("ACC123", 500);

//        Console.WriteLine("Account Number: " + b1.AccountNumber);
//        Console.WriteLine("Initial Balance: " + b1.Balance);

//        b1.Deposit(200);
//        b1.Withdraw(150);

//        Console.WriteLine("Remaining Balance: " + b1.Balance);
//    }
//}


//Task2
//class Program
//{
//    static void Main(string[] args)
//    {
//        // Car object
//        Car car = new Car();
//        car.Brand = "Porsche";
//        car.Speed = 180;
//        car.Seats = 2;

//        car.Start();
//        car.DisplayInfo();
//        car.Stop();

//        Console.WriteLine(); // space

//        // Motorcycle object
//        Motorcycle bike = new Motorcycle();
//        bike.Brand = "Yamaha";
//        bike.Speed = 50;
//        bike.HasGear = true;

//        bike.Start();
//        bike.DisplayInfo();
//        bike.Stop();

//    }
//}

//Task3

//Printer p = new Printer();

//p.Print("Hiii!");
//p.Print(111);
//p.Print("Repeat this", 5);

//Task 3 subclass

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Nepali teacher
//        NepaliTeacher nTeacher = new NepaliTeacher();
//        nTeacher.Name = "Sita";
//        nTeacher.Teaching();
//        nTeacher.SalaryInfo();

//        Console.WriteLine();

//        // English teacher
//        EnglishTeacher eTeacher = new EnglishTeacher();
//        eTeacher.Name = "John";
//        eTeacher.Teaching();
//        eTeacher.SalaryInfo();
//    }
//}

//Task4
//class Program
//{
//    static void Main(string[] args)
//    {
//        AbstractCar myCar = new AbstractCar();
//        myCar.Display();
//        myCar.StartEngine();
//        myCar.StopEngine();

//        Console.WriteLine();

//        AbstractBike myBike = new AbstractBike();
//        myBike.Display();
//        myBike.StartEngine();
//        myBike.StopEngine();
//    }
//}

//Task5
//class Program
//{
//    static void Main(string[] args)
//    {
//        ElectronicsStore store = new ElectronicsStore();

//        Laptop myLaptop = new Laptop("Acer", 1200);
//        Smartphone myPhone = new Smartphone("Iphone", 800);

//        store.AddDevice(myLaptop);
//        store.AddDevice(myPhone);

//        Console.WriteLine("\n--- All Device Details ---\n");
//        store.ShowAllDeviceDetails();
//    }
//}
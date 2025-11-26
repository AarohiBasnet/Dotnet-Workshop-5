public class Task1
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Public property: only get
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property: set is private & validates balance
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance must be greater than 0.");
            }
        }
    }

    // Constructor
    public Task1(string accNum, double initialBalance)
    {
        accountNumber = accNum;
        Balance = initialBalance;
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount!");
        }
    }
}
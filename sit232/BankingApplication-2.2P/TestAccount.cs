namespace BankingApplication
{
    class TestAccount
    {
        static void Main(string[] args)
        {
            // Creating new Account object
            Account tim = new Account(110, "Tim Stevens");

            // Testing property
            Console.WriteLine($"Welcome, {tim.Name}.");

            // Testing methods
            tim.Print();
            tim.Deposit(500);
            tim.Withdraw(100);
        }
    }
}

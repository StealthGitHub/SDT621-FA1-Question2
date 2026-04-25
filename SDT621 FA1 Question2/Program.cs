using System;

namespace SDT621_FA1_Question2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CTU Simple ATM System ===");

            string name;
            Console.Write("HI , WHAT IS YOUR NAME? \n");
            name = Console.ReadLine().ToUpper();
            Console.WriteLine("");

            Console.WriteLine("Welcome " + name);

            double balance;
            Console.Write("Enter account balance: ");
            balance = Convert.ToDouble(Console.ReadLine());
            

            // Display current balance
            Console.WriteLine($"Current Balance: R{balance:F2}");

            // Get valid withdrawal amount
            double withdrawalAmount = GetValidAmount("Enter amount to withdraw: ");

            // Check if sufficient funds
            if (withdrawalAmount > balance)
            {
                Console.WriteLine("Insufficient funds. Transaction cancelled.");
            }
            else
            {
                // Perform transaction
                balance -= withdrawalAmount;

                // Get current date and time
                DateTime transactionTime = DateTime.Now;

                // Display results
                Console.WriteLine("\n--- Transaction Successful ---");
                Console.WriteLine($"Withdrawn Amount: R{withdrawalAmount:F2}");
                Console.WriteLine($"Remaining Balance: R{balance:F2}");
                Console.WriteLine("Transaction Time: " + transactionTime);
            }
        }

        // Method to validate numeric input
        static double GetValidAmount(string message)
        {
            double amount;
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out amount) && amount > 0)
                {
                    return amount;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a positive numeric value.");
                }
            }
        }
    }
}
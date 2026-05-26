using System;
using System.Collections.Generic;

namespace ConsoleBankingApp
{
    // Bank Account Class
    class BankAccount
    {
        // Properties
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }

        // Private Balance
        private double Balance;

        // Transaction History
        private List<string> Transactions = new List<string>();

        // Constructor
        public BankAccount(string holder, string number, double balance)
        {
            AccountHolder = holder;
            AccountNumber = number;
            Balance = balance;
        }

        // Get Balance
        public double GetBalance()
        {
            return Balance;
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            Balance += amount;
            Transactions.Add("Deposited: Rs." + amount);
        }

        // Withdraw Method
        public bool Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Transactions.Add("Withdrawn: Rs." + amount);
                return true;
            }

            return false;
        }

        // Show Transactions
        public void ShowTransactions()
        {
            Console.WriteLine("\n--- Transaction History ---");

            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
            }
            else
            {
                foreach (string item in Transactions)
                {
                    Console.WriteLine(item);
                }
            }
        }
    }

    // Main Program Class
    class Program
    {
        static void Main(string[] args)
        {
            // Create Bank Account Object
            BankAccount account = new BankAccount(
                "Piruthushan",
                "ACC1001",
                5000
            );

            bool running = true;

            // Main Loop
            while (running)
            {
                ShowWelcomeMessage();
                ShowMenu();

                Console.Write("Enter choice: ");

                int choice;

                // Input Validation
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        ShowAccountDetails(account);
                        break;

                    case 2:
                        DepositMoney(account);
                        break;

                    case 3:
                        WithdrawMoney(account);
                        break;

                    case 4:
                        account.ShowTransactions();
                        break;

                    case 5:
                        running = false;
                        Console.WriteLine("Thank you for using the banking app.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine();
            }
        }

        // Welcome Message
        static void ShowWelcomeMessage()
        {
            Console.WriteLine("================================");
            Console.WriteLine("   WELCOME TO BANK OF PRIME SYSTEM");
            Console.WriteLine("================================");
        }

        // Menu
        static void ShowMenu()
        {
            Console.WriteLine("\n1. View Account Details");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Transaction History");
            Console.WriteLine("5. Exit");
        }

        // Show Account Details
        static void ShowAccountDetails(BankAccount account)
        {
            Console.WriteLine("\n--- Account Details ---");
            Console.WriteLine("Account Holder : " + account.AccountHolder);
            Console.WriteLine("Account Number : " + account.AccountNumber);
            Console.WriteLine("Balance        : Rs." + account.GetBalance());
        }

        // Deposit Money
        static void DepositMoney(BankAccount account)
        {
            Console.Write("Enter deposit amount: ");

            double amount;

            if (double.TryParse(Console.ReadLine(), out amount))
            {
                account.Deposit(amount);
                Console.WriteLine("Deposit successful.");
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        // Withdraw Money
        static void WithdrawMoney(BankAccount account)
        {
            Console.Write("Enter withdrawal amount: ");

            double amount;

            if (double.TryParse(Console.ReadLine(), out amount))
            {
                bool success = account.Withdraw(amount);

                if (success)
                {
                    Console.WriteLine("Withdrawal successful.");
                }
                else
                {
                    Console.WriteLine("Insufficient balance.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }
    }
}
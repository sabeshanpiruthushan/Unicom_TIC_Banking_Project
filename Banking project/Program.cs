//namespace Banking_project
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            // PART 1
//            Console.WriteLine("BANK OF PRIME");
//            Console.WriteLine("=================================================");
//            Console.WriteLine("WELCOME TO THE BANK OF PRIME");
//            Console.WriteLine("=================================================");

//            // PART 2
//            string accountholdername = "";
//            string accountnumber = "";
//            double accountbalance = 0;

//            // PART 3
//            Console.Write("Enter Your Name : ");
//            accountholdername = Console.ReadLine();

//            Console.Write("Enter Your Account Number : ");
//            accountnumber = Console.ReadLine();

//            Console.Write("Enter Opening Balance : ");
//            accountbalance = Convert.ToDouble(Console.ReadLine());

//            Console.Clear();

//            bool user01 = true;

//            while (user01)
//            {
//                Console.WriteLine("\n==================================");
//                Console.WriteLine("WELCOME TO THE BANK OF PRIME");
//                Console.WriteLine("==================================");

//                // MENU
//                Console.WriteLine("1). VIEW ACCOUNT");
//                Console.WriteLine("2). CHECK BALANCE");
//                Console.WriteLine("3). DEPOSIT");
//                Console.WriteLine("4). WITHDRAW");
//                Console.WriteLine("5). EXIT");

//                Console.Write("\nSelect Your Bank Activity Number : ");
//                string menu = Console.ReadLine();

//                switch (menu)
//                {
//                    // VIEW ACCOUNT
//                    case "1":

//                        Console.WriteLine("\n===== ACCOUNT DETAILS =====");

//                        Console.WriteLine("Account Holder Name : " + accountholdername);
//                        Console.WriteLine("Account Number      : " + accountnumber);
//                        Console.WriteLine("Account Balance     : $" + accountbalance.ToString("F2"));

//                        break;

//                    // CHECK BALANCE
//                    case "2":

//                        Console.WriteLine("\n===== CHECK BALANCE =====");

//                        Console.WriteLine("Your Current Balance is : $" + accountbalance.ToString("F2"));

//                        break;

//                    // DEPOSIT
//                    case "3":

//                        Console.WriteLine("\n===== DEPOSIT =====");

//                        Console.Write("Enter Deposit Amount : ");
//                        double deposit = Convert.ToDouble(Console.ReadLine());

//                        if (deposit > 0)
//                        {
//                            accountbalance += deposit;

//                            Console.WriteLine("Deposit Successful!");
//                            Console.WriteLine("New Balance : $" + accountbalance.ToString("F2"));
//                        }
//                        else
//                        {
//                            Console.WriteLine("Invalid Deposit Amount!");
//                        }

//                        break;

//                    // WITHDRAW
//                    case "4":

//                        Console.WriteLine("\n===== WITHDRAW =====");

//                        Console.Write("Enter Withdraw Amount : ");
//                        double withdraw = Convert.ToDouble(Console.ReadLine());

//                        if (withdraw > 0)
//                        {
//                            if (withdraw <= accountbalance)
//                            {
//                                accountbalance -= withdraw;

//                                Console.WriteLine("Withdraw Successful!");
//                                Console.WriteLine("Remaining Balance : $" + accountbalance.ToString("F2"));
//                            }
//                            else
//                            {
//                                Console.WriteLine("Insufficient Balance!");
//                            }
//                        }
//                        else
//                        {
//                            Console.WriteLine("Invalid Withdraw Amount!");
//                        }

//                        break;

//                    // EXIT
//                    case "5":

//                        Console.WriteLine("Thank You For Using BANK OF PRIME");
//                        user01 = false;

//                        break;

//                    // INVALID
//                    default:

//                        Console.WriteLine("Invalid Menu Choice!");

//                        break;
//                }
//            }
//        }


//    }


//}
















using System;

namespace Banking_project
{
    internal class Program
    {
        static void Main()
        {
            // BANK TITLE
            Console.WriteLine("==================================");
            Console.WriteLine("         BANK OF PRIME            ");
            Console.WriteLine("==================================");
            Console.WriteLine("    WELCOME TO THE BANK OF PRIME  ");
            Console.WriteLine("==================================");

            // VARIABLES
            string accountHolderName;
            string accountNumber;
            double accountBalance;

            // USER INPUT
            Console.Write("\nEnter Your Name : ");
            accountHolderName = Console.ReadLine();

            Console.Write("Enter Your Account Number : ");
            accountNumber = Console.ReadLine();

            // OPENING BALANCE VALIDATION
            Console.Write("Enter Opening Balance : ");

            while (!double.TryParse(Console.ReadLine(), out accountBalance) || accountBalance < 0)
            {
                Console.Write("Invalid Amount! Enter Again : ");
            }

            Console.Clear();

            bool running = true;

            while (running)
            {
                // MENU
                Console.WriteLine("==================================");
                Console.WriteLine("       BANK OF PRIME MENU");
                Console.WriteLine("==================================");

                Console.WriteLine("1. VIEW ACCOUNT");
                Console.WriteLine("2. CHECK BALANCE");
                Console.WriteLine("3. DEPOSIT");
                Console.WriteLine("4. WITHDRAW");
                Console.WriteLine("5. EXIT");

                Console.Write("\nSelect Your Choice : ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    // VIEW ACCOUNT
                    case "1":

                        Console.WriteLine("\n===== ACCOUNT DETAILS =====");

                        Console.WriteLine("Account Holder Name : " + accountHolderName);
                        Console.WriteLine("Account Number      : " + accountNumber);
                        Console.WriteLine("Account Balance     : $" + accountBalance.ToString("F2"));

                        break;

                    // CHECK BALANCE
                    case "2":

                        Console.WriteLine("\n===== CURRENT BALANCE =====");

                        Console.WriteLine("Your Balance : $" + accountBalance.ToString("F2"));

                        break;

                    // DEPOSIT
                    case "3":

                        Console.WriteLine("\n===== DEPOSIT =====");

                        Console.Write("Enter Deposit Amount : ");

                        if (double.TryParse(Console.ReadLine(), out double deposit))
                        {
                            if (deposit > 0)
                            {
                                accountBalance += deposit;

                                Console.WriteLine("Deposit Successful!");
                                Console.WriteLine("Updated Balance : $" + accountBalance.ToString("F2"));
                            }
                            else
                            {
                                Console.WriteLine("Deposit Amount Must Be Greater Than 0!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Input!");
                        }

                        break;

                    // WITHDRAW
                    case "4":

                        Console.WriteLine("\n===== WITHDRAW =====");

                        Console.Write("Enter Withdraw Amount : ");

                        if (double.TryParse(Console.ReadLine(), out double withdraw))
                        {
                            if (withdraw > 0)
                            {
                                if (withdraw <= accountBalance)
                                {
                                    accountBalance -= withdraw;

                                    Console.WriteLine("Withdraw Successful!");
                                    Console.WriteLine("Remaining Balance : $" + accountBalance.ToString("F2"));
                                }
                                else
                                {
                                    Console.WriteLine("Insufficient Balance!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Withdraw Amount Must Be Greater Than 0!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Input!");
                        }

                        break;

                    // EXIT
                    case "5":

                        Console.WriteLine("\nThank You For Using BANK OF PRIME");
                        running = false;

                        break;

                    // INVALID CHOICE
                    default:

                        Console.WriteLine("Invalid Menu Choice!");

                        break;
                }

                Console.WriteLine();
            }
        }
    }
}


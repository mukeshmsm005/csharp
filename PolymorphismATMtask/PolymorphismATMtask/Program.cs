using System;

namespace PolymorphismATMtask
{
    
    public class BankAccount
    {
        public int bankbalance = 5000;

        public virtual void Account_info()
        {
            Console.WriteLine("Account Holder: MUKESH.M.S");
            Console.WriteLine("Account Number: 0005104000743976 ");
            Console.WriteLine("Account Branch: NAGERCOIL");
        }

        public virtual void Bank_Balance()
        {
            Console.WriteLine("Your account balance is " + bankbalance);
        }

        public virtual void Withdraw()
        {
            Console.WriteLine("Enter Withdraw amount:");
            int amount = int.Parse(Console.ReadLine());

            if (amount <= bankbalance)
            {
                bankbalance -= amount;
                Console.WriteLine($"{amount} Rs withdrawn successfully.");
                Console.WriteLine("Your current balance is " + bankbalance);
            }
            else
            {
                Console.WriteLine("Insufficient balance");
            }
        }

        public virtual void Deposit()
        {
            Console.WriteLine("Enter Deposit amount:");
            int dep = int.Parse(Console.ReadLine());

            bankbalance += dep;
            Console.WriteLine($" {dep} rs deposited successfully.");
            Console.WriteLine("Your current balance is " + bankbalance);
        }
    }


    public class ATM : BankAccount
    {
        public override void Account_info()
        {
            Console.WriteLine("ATM Accessing -> Account Holder: MUKESH.M.S");
            base.Account_info();
        }

        public override void Bank_Balance()
        {
            Console.WriteLine("ATM Accessing -> Checking Balance...");
            base.Bank_Balance();
        }

        public override void Withdraw()
        {
            Console.WriteLine("ATM Accessing -> Withdrawn Process...");
            base.Withdraw();
        }

        public override void Deposit()
        {
            Console.WriteLine("ATM Accessing -> Deposit Process...");
            base.Deposit();
        }
    }


    internal class Program
    {
        static void Main()
        {
            BankAccount acc = new ATM(); // Upcasting
            int option = 0;

            while (option != 5)
            {
                Console.WriteLine("\n----- ATM Menu -----");
                Console.WriteLine("1. Account Info");
                Console.WriteLine("2. Bank Balance");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Deposit");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your option: ");
                option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        acc.Account_info();
                        break;
                    case 2:
                        acc.Bank_Balance();
                        break;
                    case 3:
                        acc.Withdraw();
                        break;
                    case 4:
                        acc.Deposit();
                        break;
                    case 5:
                        Console.WriteLine("Thank you");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}


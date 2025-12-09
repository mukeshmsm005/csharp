using System;

public class Program
{
    public int bankbalance;
    public static void Account_info()
    {
        Console.WriteLine("Account Holder: MUKESH MS");
        Console.WriteLine("Account Number: 0005104000743976 ");
        Console.WriteLine("Account Branch: MANALIKARAI");
    }

    public void Bank_Balance()
    {
        Console.WriteLine("Your accont balance is " + bankbalance);
    }

    public void Withdraw()
    {
        Console.WriteLine("How much amount do you withdraw now ?");
        int amount = int.Parse(Console.ReadLine());

        if (amount < bankbalance)
        {
            bankbalance -= amount;
            Console.WriteLine("Your amount {amount} is withdraw successfully...");
            Console.WriteLine("Your current balance now" + bankbalance);
        }
        else
        {
            Console.WriteLine("insufficent balance in your account");
        }
    }

    public void deposit()
    {
        Console.WriteLine("How much of amount do you deposit now ?");
        int dep = int.Parse(Console.ReadLine());

        bankbalance += dep;

        Console.WriteLine("Your amount + dep + is deposit successfully...");
        Console.WriteLine("Your current balance now" + bankbalance);
    }


    static void Main(string[] args)
    {
        Program p = new Program();
        int option = 0;
        while (option != 5)
        {
            Console.WriteLine("what i do now ?");
            Console.WriteLine("1. Account info \n 2. Bank Balance \n 3. Withdraw \n 4. Deposit");
            Console.WriteLine("--------------------------------------------------------------------");

            Console.Write("Enter your Option:");
            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    {
                        Account_info();
                    }
                    break;
                case 2:
                    {

                        p.Bank_Balance();
                    }
                    break;
                case 3:
                    {

                        p.Withdraw();
                    }
                    break;
                case 4:
                    {

                        p.deposit();
                    }
                    break;

            }
        }
        Console.WriteLine("Thank you for visiting our bank....");
    }
}

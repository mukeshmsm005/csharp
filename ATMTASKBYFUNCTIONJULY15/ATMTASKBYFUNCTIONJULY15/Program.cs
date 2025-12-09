using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMTASKBYFUNCTIONJULY15
{

    public class callbyvalue_Balance
    {
        public int Balance = 10000;

        public int CheckBalance(ref int balance)
        {
            balance = Balance;
            return balance;
        }
    }

    public class callbyvalue_Deposit : callbyvalue_Balance

    {
        public int deposit(int dep)
        {
            if (dep > 0)
            {
                Balance += dep;
                return Balance;
            }
            else
            {
                Console.WriteLine("Deposit amount should be greater than 0.");
                return Balance;
            }
        }
    }

    internal class callbyvalue_Withdraw : callbyvalue_Deposit
    {
        public int Withdraw(int withdraw)
        {
            if (withdraw <= Balance && withdraw > 0)
            {
                Balance -= withdraw;
                return Balance;
            }
            else
            {
                Console.WriteLine("Insufficient funds");
                return Balance;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            callbyvalue_Withdraw cw = new callbyvalue_Withdraw();

            while (true)
            {

                
                Console.WriteLine("1. CheckBalance \n 2. Withdrawal \n 3. Deposit \n 4. Exit");

                

                Console.WriteLine("Choose Above the option >>>>>");
                int option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        {
                            int currentBalance = 0;
                            cw.CheckBalance(ref currentBalance);
                            Console.WriteLine($"The current Balance is :{currentBalance}");

                        }
                        break;
                    case 2:
                        {
                            Console.Write("Enter your withdrawal amount..");
                            int inputwith = int.Parse(Console.ReadLine());

                            int afterwith = cw.Withdraw(inputwith);
                            Console.WriteLine("Now Current Balance is : " + afterwith);
                        }
                        break;
                    case 3:
                        {
                            Console.Write("Enter your deposit amount..");
                            int inputdep = int.Parse(Console.ReadLine());

                            int afterdep = cw.deposit(inputdep);
                            Console.WriteLine("Now Current Balance is : " + afterdep);

                        }
                        break;
                    case 4:
                        {
                            Console.Write("Thank you for visiting our ATM..");
                            return;
                        }
                        break;

                }

            }
        }
    }
}

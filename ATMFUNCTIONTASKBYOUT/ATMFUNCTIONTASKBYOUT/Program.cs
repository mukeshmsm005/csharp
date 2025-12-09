using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ATMFUNCTIONTASKBYOUT
{
    public class A
    {
        public void AccountDeatils()
        {
            Console.WriteLine("_");
            Console.WriteLine();
            Console.WriteLine("Account No: 0005104000743976");
            Console.WriteLine("Account Holder: MUKESH");
            Console.WriteLine("IFSC Code: IBKL0000005");
            Console.WriteLine("MICR Code: 12345");
            Console.WriteLine("Branch: NAGERCOIL");
            Console.WriteLine();
            Console.WriteLine("_");
        }
    }

    public class B
    {
        public void BalanceEnquiry(int accountBalance)
        {
            //  accountBalance = accountBalance;
            Console.WriteLine("_");
            Console.WriteLine();
            Console.WriteLine("Current balance: " + accountBalance);
            Console.WriteLine("Total balance: " + accountBalance);
            Console.WriteLine();
            Console.WriteLine("_");
        }
    }

    public class C
    {
        public void WithdrawAmount(int bal, out int accountBalance)
        {
            accountBalance = bal; // Initialize accountBalance

            Console.Write("Enter withdrawal amount: ");
            Atm amt = new Atm();
            int withdrawAmt = amt.WithdrawAmount(accountBalance);
            Console.WriteLine();
            int pin = 1234; // Fixed declaration issue
            Atm getPin = new Atm();
            int pinNo = getPin.GetPin();
            int pinCount = 1;
            while (pinCount < 3)
            {
                if (pin == pinNo)
                {
                    bal -= withdrawAmt;
                    accountBalance = bal;
                    Console.WriteLine("_");
                    Console.WriteLine();
                    Console.WriteLine("Current balance: " + accountBalance);
                    Console.WriteLine();
                    Console.WriteLine("_");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid pin. Please try again");
                    pinCount++;
                    pinNo = getPin.GetPin();
                }
            }

        }
    }

    public class D
    {
        public void DepositAmount(int bal, out int accountBalance)
        {
            accountBalance = bal; // Initialize accountBalance

            Console.Write("Enter deposit amount: ");
            Atm dpAmt = new Atm();
            int depositAmt = dpAmt.DepositAmount();
            Console.WriteLine();
            int pin = 1234; // Fixed declaration issue
            Atm getPinNo = new Atm();
            int pinNo = getPinNo.GetPin();
            int pinCount = 1;
            while (pinCount < 3)
            {
                if (pin == pinNo)
                {
                    bal += depositAmt;
                    accountBalance = bal;
                    Console.WriteLine("_");
                    Console.WriteLine();
                    Console.WriteLine("Current balance: " + accountBalance);
                    Console.WriteLine();
                    Console.WriteLine("_");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid pin. Please try again");
                    pinCount++;
                    pinNo = getPinNo.GetPin();
                }
            }
        }
    }

    public class Atm
    {
        public int GetPin()
        {
            Console.Write("Enter your pin: ");
            int pin = int.Parse(Console.ReadLine());
            return pin;
        }


        public int WithdrawAmount(int bal)
        {
            bool amtNotValid = true;
            while (amtNotValid)
            {
                int amount = int.Parse(Console.ReadLine());
                if (bal >= amount)
                {
                    amtNotValid = false;
                    return amount; // Return the valid amount
                }
                else
                {
                    Console.Write("Insufficient balance. \nEnter valid amount: ");
                }
            }
            return 0;
        }

        public int DepositAmount()
        {
            bool amtNotValid = true;
            while (amtNotValid)
            {
                int amount = int.Parse(Console.ReadLine());
                if (amount >= 500 && amount <= 50000)
                {
                    amtNotValid = false;
                    return amount; // Return the valid amount
                }
                else
                {
                    Console.WriteLine("Enter a valid amount between 500 and 50000.");
                }
            }
            return 0;
        }



        static void Main()
        {
            A ad = new A();
            B be = new B();
            C wa = new C();
            D da = new D();
            Atm atm = new Atm();
            int pinNo = 1234; // Fixed declaration issue
            Console.WriteLine("...Welcome...");
            int pin = atm.GetPin();
            Console.WriteLine();

            int pwtcount = 1;

            while (pwtcount < 3)
            {
                if (pinNo == pin)
                {
                    int accountBalance = 10000; // Fixed declaration issue
                    bool action = true;

                    while (action)
                    {

                        Console.WriteLine();
                        Console.WriteLine("ATM Menu...");
                        Console.WriteLine("1.Account Details");
                        Console.WriteLine("2.Balance Enquiry");
                        Console.WriteLine("3.Withdraw Amount");
                        Console.WriteLine("4.Deposit Amount");
                        Console.WriteLine("5.Exit");
                        Console.WriteLine();
                        Console.Write("Choose option: ");
                        string userInput = Console.ReadLine();
                        Console.WriteLine();


                        switch (userInput)
                        {
                            case "1":
                                ad.AccountDeatils();
                                break;
                            case "2":
                                be.BalanceEnquiry(accountBalance);
                                break;
                            case "3":
                                wa.WithdrawAmount(accountBalance, out accountBalance);
                                break;
                            case "4":
                                da.DepositAmount(accountBalance, out accountBalance);
                                break;
                            default:
                                Console.WriteLine("Thank you for visit Indian bank.");
                                action = false;
                                break;
                        }
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid pin. Please try again.");
                    pwtcount++;
                    pin = atm.GetPin();
                }
            }

        }
    }
}

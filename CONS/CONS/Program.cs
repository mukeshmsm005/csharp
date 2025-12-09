using System;

namespace DNFSD_14
{
    class Deposit
    {
        static int balance;
        static int deposit;
        public Deposit(ref int balance)
        {
            Deposit.balance = balance;
            Deposit.Dep();
            balance = Deposit.balance;

        }
        private static void Dep()
        {
            Console.WriteLine("Enter a Deposit Amount  : ");
            deposit = int.Parse(Console.ReadLine());
            balance += deposit;
            Console.WriteLine($"Deposited Amount  : {deposit}\nCurrent Balance  : {balance}");

        }

    }
    internal class Program
    {
        private static void Main(string[] args)
        {
            int balance = 10000;
            Console.WriteLine("Before calling function  :  " + balance);
            Deposit d = new Deposit(ref balance);
            Console.WriteLine("After calling Function  : " + balance);

        }
    }
}

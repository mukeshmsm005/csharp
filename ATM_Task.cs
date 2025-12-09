using System;

namespace Myproject
{

class ATM_Task

    {


    Console.WriteLine("Enter The Password");

    string pin = "1996";
    string pass = Console.ReadLine();



    int balance = 20000;

    if (pin==pass)
    {
        Console.WriteLine("Pin Number Is Matched");  
    }
    while (true)
    {

        Console.WriteLine("Enter Your Option" + 1);
        Console.WriteLine("Enter Your Option" + 2);
        Console.WriteLine("Enter Your Option" + 3);
        Console.WriteLine("Enter Your Option" + 4);
        Console.WriteLine("Enter Your Option" + 5);

        Console.WriteLine("Enter a option");
        int option = int.Parse(Console.ReadLine());

        if (option == 5)
        {
            Console.WriteLine("your coding is exit");
            break;
        }

        switch (option)
        {
            case 1:
                Console.WriteLine("Enter The Password");
                pass = Console.ReadLine();

                if (pin == pass)
                {

                    Console.WriteLine("Account Holder Name is : karrem");
                    Console.WriteLine("Account Number is : 1245678436");
                    Console.WriteLine("Enter The Password");
                    Console.WriteLine("Enter a option");
                }
                else
                {

                }
                break;
            case 2:
                Console.WriteLine("Enter The Password");
                pass = Console.ReadLine();

                if (pin == pass)
                {
                    Console.WriteLine("Account Balance is :" + balance);
                    Console.WriteLine("Enter The Password");
                    Console.WriteLine("Enter a option");
                }

                else
                {

                }

            case 3:
                Console.WriteLine("Enter The Password");
                pass = Console.ReadLine();

                if (pin == pass)
                {
                    Console.Write("Enter Your Withdarw Amount");
                    int withdraw = int.Parse(Console.ReadLine());

                    if (withdraw < balance)
                    {
                        balance -= withdraw;
                        Console.Write("");

                        Console.WriteLine("your withdrawal amount " + withdraw + "\n" + "your remainder balance " + balance);
                    break;
                }
                else
                {
                    break;
                }
                
            }

                else
                {
                    Console.WriteLine("insufficient Balance");
                break;
            }

             case 4:
                Console.WriteLine("Enter The Password");
                pass = Console.ReadLine();

                if (pin == pass)
                {
                    Console.Write("Enter Your Withdarw Amount");
                    int deposit = int.Parse(Console.ReadLine());
                    if (deposit >= 0)
                    {
                        balance += deposit;
                        Console.Write("");

                        Console.WriteLine("your deposit amount " + deposit + "\n" + "your remainder balance " + balance);
                    }
                }
                else
                {
                    Console.WriteLine("Insufficient Balance");
                }
                break;

            case 5:
                Console.WriteLine("Enter The Password");
                pass = Console.ReadLine();

                if (pin == pass)
                {
                    Console.WriteLine("your code exit");

                }

                break;







    }

}

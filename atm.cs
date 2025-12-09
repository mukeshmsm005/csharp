//ATM TRANSACTION TASK

using System;

namespace Myproject
{
	class atm
	{
	    static void Main()
	    {

	    	int pin_number=1234;
	    	double balance = 10000;

	    	Console.WriteLine("Enter pin number:");
			  int pin =int.Parse(Console.ReadLine());

			  if(pin == pin_number)
			  {

	    	    Console.WriteLine("Enter Your Option:");
	    	    Console.WriteLine("1. Account Details");
            Console.WriteLine("2. Balance Enquiry");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Deposit");
            Console.WriteLine("5.Exit")

            Console.Write("Enter your choice (1-5): ");
            string input = Console.ReadLine();
            while(true)
            {

            
            switch(input)
            {

              case 1:
              {
              	Console.WriteLine("Enter pin number:");
			          int pin =int.Parse(Console.ReadLine());

			        if(pin == pin_number)
			        {
			        	Console.WriteLine("Account Holder Name is Mukesh.M.S");
			        	Console.WriteLine("Account_number is 12345")
			    	
			        }
			        else
			        {
			        	Console.WriteLine("Pin Number Wrong")
			        }
			        break;

			        case 2:

			        {
              	Console.WriteLine("Enter pin number:");
			          int pin =int.Parse(Console.ReadLine());

			        if(pin == pin_number)
			        {
			        	Console.WriteLine("Account Balance is" + balance);
			        
			    	
			        }
			        else
			        {
			        	Console.WriteLine("Pin Number Wrong")
			        }
			        break;

			        case 3:
			        {
              	Console.WriteLine("Enter pin number:");
			          int pin =int.Parse(Console.ReadLine());

			        if(pin == pin_number)
			        {
			        	Console.Write("Enter Your Withdarw Amount");
                int withdraw = int.Parse(Console.ReadLine());

                  if(withdraw < balance)
                  {
                  	balance -= withdraw;
                  	Console.WriteLine("Your Current Balance is" + balance);


                  }
                  else if(withdraw > balance)
                  {
                  	Console.WriteLine("Please Enter Lesser Value")
                  }
			    	
			        }
			        else
			        {
			        	Console.WriteLine("Pin Number Wrong")
			        }
			        break;

			        case 4:
			        {
              	Console.WriteLine("Enter pin number:");
			          int pin =int.Parse(Console.ReadLine());

			        if(pin == pin_number)
			        {
			        	Console.Write("Enter Your Deposit Amount");
                int Deposit = int.Parse(Console.ReadLine());

                  if(Deposit > 0)
                  {
                  	balance += Deposit;
                  	Console.WriteLine("Your Current Balance is" + balance);


                  }
                  else if(withdraw > balance)
                  {
                  	Console.WriteLine("Please Enter Lesser Value")
                  }
			    	
			        }
			        else
			        {
			        	Console.WriteLine("Pin Number Wrong")
			        }
			        break;
			        case 5:
			        {
			        	Console.WriteLine("Enter pin number:");
			          int pin =int.Parse(Console.ReadLine());

			          if (pin==pin_number)
			          {
			          	Console.WriteLine("Exit");
			          	Console.WriteLine("Thank You For Using ATM");
			          }

			        }

              }




            }
	    
	    }
	}
}
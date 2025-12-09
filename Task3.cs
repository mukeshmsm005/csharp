using System;

namespace Myproject
{
	class Task3
	{
	    static void Main()
	    {
	    	while(true)
	    	{
	        Console.WriteLine("Enter Option:");
	        string Option=Console.ReadLine();

	        if (Option=="exit")
	        {
	        	Console.WriteLine("Exit");
	        	break;

	        }


	        Console.WriteLine("Enter First Number:");
	        int a =  int.Parse(Console.ReadLine());

	        Console.WriteLine("Enter Second Number:");
	        int b =  int.Parse(Console.ReadLine());

	        

	            switch(Option)
	            {
	        	case "+":
	        	    Console.WriteLine("Addition of two number is" + (a+b));
	     
	        	    break;

	        	case "-":
	        	Console.WriteLine("Subtraction of two number is" + (a - b));
	        	break;

	        	case "*":
	        	Console.WriteLine("Multiplication of two number is" + (a*b));
	        	break;

	        	case "/":
	        	Console.WriteLine("Division of two number is" + (a/b));
	        	break;

	        	default:
	        	Console.WriteLine();
	        	break;
	            }
	        }

	        
	    }
	}
}
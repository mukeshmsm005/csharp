using System;

namespace Myproject
{
	class Task2
	{
		static void Main()
		{
			Console.WriteLine("Enter number 1 :");
	    	int num1=int.Parse(Console.ReadLine());

	    	Console.WriteLine("Enter number 2:");
	    	int num2=int.Parse(Console.ReadLine());

	    	Console.WriteLine("Enter number 3:");
	    	int num3=int.Parse(Console.ReadLine());

	    	

	    	if (num1 > num2 && num1>num3)
	    	

	    	{
	    		Console.WriteLine(" num1 is highest number");
	    		if (num2> num3)
	    		{
	    			Console.WriteLine(" num2 is second highest number");
	    			Console.WriteLine(" num3 is lowest number");
	    		}
	    		else
	    		{
	    			Console.WriteLine(" num3 is second highest number");
	    			Console.WriteLine(" num 2 is lowest number");

	    		}

	    	}



	    	 else if (num2 > num1 && num2>num3)
	    	

	    	{
	    		Console.WriteLine(" num2 is highest number");
	    		if (num1> num3)
	    		{
	    			Console.WriteLine(" num1 is second highest number");
	    			Console.WriteLine(" num3 is lowest number");
	    		}
	    		else
	    		{
	    			Console.WriteLine(" num3 is second highest number");
	    			Console.WriteLine(" num1 is lowest number");
	    		}

	    	}

	    	 else if (num3 > num1 && num3>num2)
	    	

	    	{
	    		Console.WriteLine(" num3 is highest number");
	    		if (num1> num2)
	    		{
	    			Console.WriteLine(" num1 is second highest number");
	    			Console.WriteLine(" num2 is lowest number");
	    		}
	    		else
	    		{
	    			Console.WriteLine(" num2 is second highest number");
	    			Console.WriteLine(" num1 is lowest number");
	    		}

	    	}




	    	



		}
	}
}
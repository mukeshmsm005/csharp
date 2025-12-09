using System;

namespace Myproject
{
	class Task1
	{
	    static void Main()
	    
	    {
	    	Console.WriteLine("Enter a number");
	    	int num=int.Parse(Console.ReadLine());

	    	if (num>0)
	    	{
	    		Console.WriteLine(num +"num is a positive number");
	    	}
	    	else if (num<0)
	    	{
	    		Console.WriteLine(num +"num is a negative number");
	    	}
	    	else
	    	{
	    		Console.WriteLine(num +"num is a zero");
	    	}
	    	

	    }

	}
}


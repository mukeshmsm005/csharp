using System;

namespace Myproject
{
	class Conversion
	{
	   static void Main()
	    {
		
	        Console.WriteLine("Enter a Number");
	        string userValue =  Console.ReadLine();

	       Console.WriteLine("Value of userValue = "+userValue);
	       Console.WriteLine("DataType of userValue = "+userValue.GetType()  );
/*
	   //using convert method
	
                    int userData = Convert.ToInt32(userValue);

	    Console.WriteLine("DataType of userData = "+ userData.GetType());  


	    Console.WriteLine("Enter a integer value");
	    int value = Convert.ToInt32( Console.ReadLine());

	    Console.WriteLine("DataType od value = "+value);

	   //parse Method
               
	   Console.WriteLine("Enter a Decimal point value");
	   float number =  float.Parse(Console.ReadLine());

	   
	     Console.WriteLine("Enter a Decimal point value");
	   float number =  float.Parse(Console.ReadLine());

	   
	  Console.WriteLine(number + " " + number.GetType()); */

		//integer to string
	   Console.WriteLine("Enter a Integer Value");
	   int x =  int.Parse(Console.ReadLine()); //convert string to int

	 Console.WriteLine(x + " " + x.GetType());  //integer

	  string num =  Convert.ToString(x); //integer to String
	 
	Console.WriteLine(num.GetType()); //string
			       

	    }
	}

}


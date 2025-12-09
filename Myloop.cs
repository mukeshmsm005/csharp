using System;

namespace Myproject
{
	class Myloop
	{
	    static void Main()
	    {
	    	//for loop
	    	/*
	        for (int i=1; i<=10;i++)
	        {
	        	Console.WriteLine("Value of i="+i);

	        }*/

	        //While Loop
	        /*
	        int i=10;
	        while (i>=1)
	        {
	        	Console.WriteLine("Value of i="+i);
	        	i--;
	        }
	        */

	        /*
	        string username="admin";
	        int password=1234;

	        Console.WriteLine("Enter your user name");
	        string userName_value=Console.ReadLine();

	        Console.WriteLine("Enter your Password");
	        int Password =int.Parse(Console.ReadLine());

	        while (username != userName_value || password != Password)
	        {
	        	Console.WriteLine("Password or username incorrect");
	        	Console.WriteLine("ReEnter username & Password");

	        	userName_value=Console.ReadLine();
	        	Password=int.Parse(Console.ReadLine());
	        }

	        if(username==userName_value && password == Password)
	        {
	        	Console.WriteLine("Password & username Match");
	        	Console.WriteLine("Login successful");
	        }
	        */

	        //do-while loop

	        
	        /*
	        int x=1;
	        do{
	        	Console.WriteLine(x);
	        	x++;
	        }
	        while (x<=10);
	        */

	        int x=1;
	        do{
	        	Console.WriteLine(x);
	        	x++;
	        }
	        while (x>=10);

	    }
	}
}
using System;

namespace Myproject
{
             class Opperator
	{
	    static void Main()
    	     {
		/*
	     int a = 10;
	     //a++;  //post Increment
          
	     //Console.WriteLine("Calling a first time  = "+ a++);

 	    Console.WriteLine("Calling using the post dec Opp  = "+ a--);
            	     Console.WriteLine("After calling a  = " + a);
	
	     int b = 20;
	     Console.WriteLine("Calling b with pre Inc = "+ ++b);
	    Console.WriteLine("Calling b with pre dec = " + --b);

	   int c = 10;
	   int sum = c++ + ++c + c++ + ++c;

	    Console.WriteLine(c + " " + sum);  */

	    int num1 =  5;
	    int num2 = 10;
	  int sum  = num1 + num2;
	
      	    Console.WriteLine("sum of num1 + num2 = " + sum);

	    double val = 20 % 5;
       Console.WriteLine("division of num1 % num2 = " + val);
	
	   //Assigment Opp (=, +=, -=, *=, /=, %=);
	
                     int x = 20;
	   
	   x += 15;

	   Console.WriteLine("Value of x="+x);

	 //Relational Opp (<, > , <= , >= , ==, !=)
	 
	int n = 20;
	int m = 10;
    	
	Console.WriteLine("Is n less than m " + (n < m));
	Console.WriteLine("Is n greater than m " + (n > m));

	m = 20;

	Console.WriteLine("Is n and m are equal " + (n != m));
	
	//Logical (AND (&&)  OR (||)  NOT(!))
	
	//Logical AND (&&)
    	int a = 10;
	int b = 30;
	int c = 10;
	
	Console.WriteLine((a >= b) && (b > a));
	
    //Logical OR (||)
	Console.WriteLine((a != b) || (c != a));
	
	//Logical NOT (!)
	
	
	        bool result = (a != b) || (c != a);
	   	Console.WriteLine( "without using Not Opp = "+ result);
		Console.WriteLine( "After using Not Opp = "+ !result);

	 Console.WriteLine(((a != b) || (a == c)) && ((a > b) && (c < a)));

	
	    }
	}
}
	
	
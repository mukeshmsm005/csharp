using System;

namespace Myproject
{
	class vowels
	{
	    static void Main()
	    {
	    	Console.WriteLine("Enter a Letter:");

	    	string letter =Console.ReadLine();

	    	switch(letter)
	    	{
	    		case "a":
	    		case "e":
	    		case "i":
	    		case "o":
	    		case "u":
	    		Console.WriteLine("Letter is a Vowel");
	    		break;

	    	default:
				Console.WriteLine("consonent \n Enter a Vowel Letter");
				break;
		
	    	}
	    }
	}
}
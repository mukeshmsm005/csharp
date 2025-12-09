using System;

namespace Myproject
{
	class ControlLoop
	{
	    static void Main()
	    
	    {
	    //Looping Control Statement
	    //1,Break;

	    for(int i=1; i<=10; i++)
	        {
	            if (i==5)
	            {
	            	
	                break;
	            }
	            Console.WriteLine("Value of i="+i);
	        }
	        
	    

	    Console.WriteLine("-----------------------------------------------------");
	    

	    //2,Continue;

	    int x=0;
	    while(x<=10)
	    {
	    	if(x==5)
	    	{
	    		x++;
	    		continue;
	    	}
	    	Console.WriteLine("value of x="+x);
	    	x++;
	    }

	    }

	    int x=0;
	    while (x <=10)
	    {
	    	if(x==5)
	    	{
	    		goto last;
	    	}
	       Console.WriteLine("Value of x=")
	    }
	}

}



//1-50 NUMBER DEVISIBLE BY TWO VALUES. (TWO VALUES SHOULD BE GIVEN BY USER)

using System;

namespace Myproject
{
	class Task5
	{
		static void Main()
		{
			Console.WriteLine("Enter a Number between 1 to 50:");
			int a=int.Parse(Console.ReadLine());
            
            Console.WriteLine("Enter a Number between 1 to 50:");
			int b=int.Parse(Console.ReadLine());

		    for (int i=1; i<=50; i++)
			{
                if(i%a==0)
                {
                	if(i%b==0)
                	{
                			Console.WriteLine(i + " is devisible by a and b");
                	}

                	else
                	{
                		 Console.WriteLine(i +" is devisible by a and not devisible by b");
                	}

				
			    }
			    
			   
			    else
			    {
			    Console.WriteLine(i + "is not devisible by a & b");
			    }

			}

		}
	}
}
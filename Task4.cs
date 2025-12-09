using System;

namespace Myproject
{
	class Task4
	{
		static void Main()
		{
			for (int i=5; i<=50;i=i+5)
			{
                if(i%5==0 && i%10==0)
                {
				Console.WriteLine(i +" is devisible by 5 and 10");
			    }
			    if(i%5==0 && i%10!=0)
			    {
			    Console.WriteLine(i +" is devisible by 5 and not devisible by 10");
			    }

			}
		}
	}
}
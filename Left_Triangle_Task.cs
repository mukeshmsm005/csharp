//Left Angle Triangle_TASK

using System;

namespace Myproject
{
	class Left_Triangle_task
	{
		static void Main()
		{
			/*
			Console.Write("Enter the number of Rows:");
			int Rows= int.Parse(Console.ReadLine());
			*/

			//int Rows = 5;

			for (int i=1; i<=5; i ++)  //Rows
			{
				for (int j=i; j<5; j++)
				{
				
					Console.Write(" ");
				}
				for (int k=1;k<=i;k++)
				{
					Console.Write("*");
				}
				Console.WriteLine();
			}
			
		}
	}
}

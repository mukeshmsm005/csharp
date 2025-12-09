//Right Angle Triangle_TASK

using System;

namespace Myproject
{
	class Right_Triangle_task
	{
		static void Main()
		{
			/*
			Console.Write("Enter the number of Rows:");
			int Rows= int.Parse(Console.ReadLine());
			*/

			//int Rows = 5;

			for (int i=1 ; i<=5; i ++)
			{
				for (int j=1; j<=i; j++)
				{
					Console.Write("*");
				}
				Console.WriteLine();
			}
			
		}
	}
}

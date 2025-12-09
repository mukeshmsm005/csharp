using System;

namespace Myproject
{
	class TaskPyramid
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
				Console.WriteLine("");
			}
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
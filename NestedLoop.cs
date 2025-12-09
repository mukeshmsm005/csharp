using System;

namespace Myproject
{
	class NestedLoop
	{
		static void Main()
		{
			for(int i = 1; i<=5; i++)
			{
				for (int j=1; j<=1; j++)
				{
					Console.Write("i=" +i+ "j="+j );
				}

				Console.WriteLine();
			}
		}
	}
}
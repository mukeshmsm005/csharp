using System;


namespace MyProject
{
	
	class Condition
	{
		static void Main()
		{
			if(true)
		    {
				Console.WriteLine("Excute the block in if");
		    }

			Console.WriteLine("End of If statement");

			
			Console.WriteLine("Enter your Age");
			int age = int.Parse(Console.ReadLine());

			if(age >= 18)
			{
				Console.WriteLine("Your are eligible for vote");
			}
			else
			{
				Console.WriteLine("Your are not eligible for vote");
			}
			Console.WriteLine("End of If"); */

			//If Else-if statement
			/*
			if(cond)
			{
				statement 1;

			}
			else if(cond)
			{
				statement 2;
			}
			....
			else
			{
				else block of code
			} */


			/*
			Console.WriteLine("Enter your Total Mark");
			int mark = int.Parse(Console.ReadLine());

			if(mark >= 90 && mark <= 100)
			{
				Console.WriteLine("Grade A+");
			}
			else if(mark >= 75 && mark < 90)
			{
				Console.WriteLine("Grade A");
			}
			else if(mark >= 60 && mark < 75)
			{
				Console.WriteLine("Grade B");
			}
			else if(mark >= 50 && mark < 60)
			{
				Console.WriteLine("Grade c");
			}
			else if(mark >= 35 && mark < 50)
			{
				Console.WriteLine("Pass");
			}

			else
			{
				Console.WriteLine("Fail");
			} */


			//Nested if

			Console.WriteLine("Enter a Year");
			int year = int.Parse(Console.ReadLine());

			if(year % 4 == 0)
			{
				if(year % 100 == 0)
				{
					if(year % 400 == 0)
					{
						Console.WriteLine(year + " Year is Leap Year");
					}
					else
					{
						Console.WriteLine(year + " Year is Not a Leap Year");
					}
				}
				else
				{
					Console.WriteLine(year + " Year is Leap Year");
				}
			}
			else
			{
				Console.WriteLine(year + " Year is Not a Leap Year");
			}

			//Switch statement
			//syntax
		/*
		switch(expression)
		{
			case 1:
				statement 1;
				break;
			case 2:
				statement 2;
				break;
			case 3:
				statement 3;
				break;
				.
				.
			default:
				default statement;
				break;
		}
		*/

		Console.WriteLine("Enter the day");
		string day = Console.ReadLine();

		switch(day)
		{
			case "Monday":
			Console.WriteLine("Monday is day 1");
				break;
			case "Tuesday":
				Console.WriteLine("Tuesday is day 2");
				break;
			case "Wednesday":
				Console.WriteLine("Wednesday is day 3");
				break;
			case "Thursday":
				Console.WriteLine("Thursday is day 4");
				break;
			case "Friday":
				Console.WriteLine("Friday is day 5");
				break;
			default:
				Console.WriteLine("Invalid Day \n Enter only Monday to Friday");
		}
		}

	}
}








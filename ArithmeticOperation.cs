using System;

namespace Myproject
{
	class ArithmeticOperation
	{
		static void Main()
		{

			Console.WriteLine("Enter The Password: ");

            string pin = "12345";
            string pass = Console.ReadLine();

            if (pin==pass)
                {
                    Console.WriteLine("Password Is Matched");  
                }
            else
            {
            	Console.WriteLine("Password Not Matched");
            }
            while (true)
            {

			Console.WriteLine("ArithmeticOperation");
			Console.WriteLine("1.Addition");
			Console.WriteLine("2.Subtraction");
			Console.WriteLine("3.Multiplication");
			Console.WriteLine("4.Division");
			Console.WriteLine("5.Modulus");
			Console.WriteLine("6.Exit");


			Console.WriteLine("Enter Your Option 1 -5: ");

			int Option=int.Parse(Console.ReadLine());

			if (Option == 6)
        {
            Console.WriteLine("your coding is exit");
            break;
        }

			switch (Option)
			{

			case 1:

			Console.Write("Enter the First number to add: ");
			int num3=int.Parse(Console.ReadLine());

			Console.Write("Enter the Second number to add: ");
			int num4=int.Parse(Console.ReadLine());

			int Result1=num3+num4;

			Console.WriteLine("Addition of Two numbers is " + Result1);

			break;

			case 2:

			Console.Write("Enter the First number to sub: ");
			int num5=int.Parse(Console.ReadLine());

			Console.Write("Enter the Second number to sub: ");
			int num6=int.Parse(Console.ReadLine());

			int Result2=num5-num6;

			Console.WriteLine("Subtraction of Two numbers is " + Result2 );

			break;

			case 3:

			Console.Write("Enter the First number to mul: ");
			int num7=int.Parse(Console.ReadLine());

			Console.Write("Enter the Second number to mul: ");
			int num8=int.Parse(Console.ReadLine());

			int Result3=num7*num8;

			Console.WriteLine("Multiplication of Two numbers is " + Result3);

			break;

			case 4:

			Console.Write("Enter the First number to div: ");
			int num9=int.Parse(Console.ReadLine());

			Console.Write("Enter the Second number to div: ");
			int num10=int.Parse(Console.ReadLine());

			int Result4=num9/num10;

			Console.WriteLine("division of Two numbers is " + Result4);

			break;

			case 5:

			Console.Write("Enter the First number: ");
			int num11=int.Parse(Console.ReadLine());

			Console.Write("Enter the Second number: ");
			int num12=int.Parse(Console.ReadLine());

			int Result5=num11%num12;

			Console.WriteLine("modulus of Two numbers is " + Result5 );

			break;
		}











			}

		}
	}
}
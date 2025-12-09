using System;


namespace MyProject
{
	public class Myclass
	{
	       static void Main()
	      {
		int a = 400;
		
		Console.WriteLine("value of a = "+a);
		Console.WriteLine("datatype of a = " +a.GetType() );
		Console.WriteLine();
	
		bool b = true;
		Console.WriteLine("value of b = "+b);
		Console.WriteLine("datatype of b = " +b.GetType() );
		Console.WriteLine();

		char c = 'A';
		Console.WriteLine("value of c = "+c);
		Console.WriteLine("datatype of c = " +c.GetType() );
		Console.WriteLine();

		long l = 413652627289;
		Console.WriteLine("value of l = "+l);
		Console.WriteLine("datatype of l = " +l.GetType() );
		Console.WriteLine();

	     float f = 345.78f;
		Console.WriteLine("value of f = "+f);
		Console.WriteLine("datatype of f = " +f.GetType() );
		Console.WriteLine();

		double d = 76.905;
		Console.WriteLine("value of d = "+d);
		Console.WriteLine("datatype of d = " +d.GetType() );
		Console.WriteLine();

		
		decimal Dec = 314152.925252m;
		Console.WriteLine("value of Dec= "+d);
		Console.WriteLine("datatype of Dec = " +Dec.GetType() );
		Console.WriteLine();


        int num = 400;
		/*
		
		Console.WriteLine("value of num"+num);
		Console.WriteLine("datatype of num= " +num.GetType() );
		Console.WriteLine();*/
                                 

		num = 800;

		Console.WriteLine("value of num="+num);
		Console.WriteLine();
		
		string str = "Hello C#";
		Console.WriteLine("value of str= "+str);
		Console.WriteLine("datatype of str = " +str.GetType() );
		Console.WriteLine();
		
	      }
	}

}
	
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anonymous
{
    public delegate void Display(int a, int b);
    public delegate int Disp1(int a, int b);
    class Demo
    {
        public static Display disp = delegate (int x, int y)
        {
            Console.WriteLine(x + y);
        };

        public static Disp1 DD = delegate (int x, int y)
        {
            return x + y;
        };
     }

    class program
    {

        static void Main(string[] args)
        {
            //Demo D= new Demo();
            //D.disp(10,30);
            Demo.disp.Invoke(20, 30);
            int z = Demo.DD(20, 30);
            Console.WriteLine(z);
        }
    }
    
}

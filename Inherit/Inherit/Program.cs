using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inherit
{


    class A
    {

        
        public int a = 10;
        public int b = 15;

        public void Add(int a, int b)
        {
            Console.WriteLine(a + b);
        }
    }
    class B:A
    {
        public int a = 20;
        public int b = 25;
        public void Sub()
        {
            Add(a, b);
            Console.WriteLine(base.a + base.b);
            Console.WriteLine(a + b);

        }
    
    
        static void Main(string[] args)
        {
           B b1 = new B();
            b1.Add(1, 2);
        
        }
    }
}

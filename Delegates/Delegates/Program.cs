using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    /*
     * DELEGTAES => function pointers
     * to make thread safe 
     * thread => particular task 
     * under a namespase above a class declare a delegate
     * single cast delegate
     * multicasting delegate
     * 
     * <Access specfiers> delegate Return Type Name (Parameters);
     * 
     * */

    public delegate void SampleDelegate();
    public delegate void SamDel(int a);

    class Citizen
    {
        public void kids()
        {
            Console.WriteLine("kids  :  ");
        }
        public void Adults()
        {
            Console.WriteLine("Adults  :  ");
        }

    }
    class Dodge
    {
        public void Senior(int a)
        {
            Console.WriteLine("Seniors   :  " + a);
        }
        public void Senior1(int a)
        {
            Console.WriteLine("Seniors 111  :  " + a);
        }
    }
    internal class Chief_Minister
    {
        static void Main(string[] args)
        {
            Citizen c = new Citizen();
            Dodge d = new Dodge();
            SampleDelegate s = new SampleDelegate(c.kids);  // binding

            s += c.Adults;

            s.Invoke();    // casting



            SamDel s1 = new SamDel(d.Senior);
            s1 += d.Senior1;
            s1(3);
        }
    }
}
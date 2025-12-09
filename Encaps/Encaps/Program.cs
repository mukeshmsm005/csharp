using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaps
{
    class Youtube
    {
        public int Myproperty { get; set; }
        private int videos = 200;

        public int vvid
        {
            get { return videos; }
            set {  videos = value; }
        }
        public int Getvideos()
        {
            return videos;  
        }
        public void Check()
        {
            Console.WriteLine("In a server : " + videos);
        }

        internal void Getvideos(int vid)
        {
            throw new NotImplementedException();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Youtube y = new Youtube();
            y.Check();
            int vid = y.Getvideos();
            Console.WriteLine("in Laptop : " + vid);
            Console.WriteLine("after modify in my laptop : ");
            vid = 20;
            //y.Getvideos(vid);
            Console.WriteLine("in Laptop  : " + vid);
            y.Check();

        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class newclass
    {
        public void meth1()
        {
            for(int i=1;i<=5;i++)
            {
                Console.WriteLine("Meth1 is : "+i);
                
            }
        }
        public void meth2()
        {
            for(char i='a';i<='e';i++)
            {
                Console.WriteLine("Meth2 is : " + i);
               
            }
        }
    }
    internal class MThreading2
    {
        static void Main(string[] args)
        {
            newclass nc = new newclass();
            ThreadStart tstart1 = new ThreadStart(nc.meth1);
            Thread t1 = new Thread(tstart1);
            t1.Start();
            ThreadStart tstart2 = new ThreadStart(nc.meth2);
            Thread t2 = new Thread(tstart2);
            t2.Start();

        }
    }
}

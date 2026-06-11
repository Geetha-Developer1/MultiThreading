using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class myclass
    {
        public void method1()
        {
            for(int i=1;i<=10;i++)
            {
                Console.WriteLine("Method 1 is " + i);
            }
        }
        public void method2()
        {
            for(int i=1;i<=10;i++)
            {
                Console.WriteLine("Method 2 is " + i);
            }
        }
    }
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    myclass mc = new myclass();
        //    //ThreadStart tstart = new ThreadStart(mc.method1);
        //    //Thread thr1 = new Thread(tstart);
        //    //thr1.Start();
        //    //ThreadStart tstart2 = new ThreadStart(mc.method2);
        //    //Thread thr2 = new Thread(tstart2);
        //    //thr2.Start();

        //    Thread thr1 = new Thread(mc.method1);
        //    thr1.Start();
        //    Thread thr2 = new Thread(mc.method2);
        //    thr2.Start();

        //}
    }
}

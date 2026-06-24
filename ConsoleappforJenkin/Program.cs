using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleappforJenkin
{
    internal class Program
    {
        public void Add() 
        {
            int a = 10;
            int b = 20;
            int c = a + b;
            Console.WriteLine("add=" + c);
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Add();
        }
    }
}

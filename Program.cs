using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReversingString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack stack =new Stack();
            Console.WriteLine("Enter the string:");
            string word=Console.ReadLine(); 
            stack.Reverse(word);
        }
    }
}

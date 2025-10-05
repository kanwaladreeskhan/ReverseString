using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReversingString
{
    internal class Stack
    {   public int top;
        char[] stack = new char[20];
        public Stack() 
        {
            top = -1;
        }

        public void Reverse(string word)
        {
            foreach (char c in word)
            {
               Push(c);
            }
            Console.WriteLine("The reversed string is:");
            for (int i = top; i >= 0; i--)
            {
                Console.Write(stack[i]);
            }
            Console.WriteLine();
        }
        internal bool Push(char data)
        {
            top++;
            stack[top] = data;
            return true;

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch
{
    /*
     * Switch is conditional branching statement:
     * switch consists  of cases and break
     * in case each case will execute based on the switch expression.
     * syntax:
     * switch(expression)
     * {
     * case 'a':
     * statements;
     * break;
     * case 'b':
     * statements;
     * break;
     * ...
     * default:
     * statements;
     * break;
     * }
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a character");
            char s = Convert.ToChar(Console.ReadLine());
            switch(s)
            {
                case 'a':
                case 'A':
                    Console.WriteLine("ENtered character is a vowel");
                    break;
                case 'e':
                    Console.WriteLine("Entered character is a vowel");
                    break;
                case 'i':
                    Console.WriteLine("Entered character is a vowel");
                    break;
                case 'o':
                    Console.WriteLine("Entered character is a vowel");
                    break;
                case 'u':
                    Console.WriteLine("Entered character is a vowel");
                    break;
                default:
                    Console.WriteLine("Entered character is a consontant");
                    break;



            }

        }
    }
}

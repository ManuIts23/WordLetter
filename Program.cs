using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordLetter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WordLetter");
            Word word = new Word();
            Console.WriteLine($"Generated word: {new string(word.Letters)}");
        }
    }
}


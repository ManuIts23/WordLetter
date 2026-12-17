using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordLetter
{
    public class Word
    {
        private char[] letters;
        public char[] Letters
        {
            get{return letters;}
        }
        Random rnd;

        public Word()
        {
            rnd = new Random();
            letters = new char[5];
            for(int i=0;i<letters.Length;i++)
            {
                letters[i] = (char)rnd.Next('A', 'Z' + 1);
            }
        }

        public bool ControlWord(string word)
        {
            foreach(char letter in word)
            {
                if(!letters.Contains(letter))
                {
                    return false;
                }
            }
            return true;
        }

    }
}

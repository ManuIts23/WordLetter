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
            letters = new char[6];
            for(int i=0;i<letters.Length;i++)
            {
                letters[i] = (char)rnd.Next('A', 'Z' + 1);
            }
        }
        public void NewWord()
        {
            for(int i=0;i<letters.Length;i++)
            {
                letters[i] = (char)rnd.Next('A', 'Z' + 1);
            }
        }
        private bool Controll(string word)
        {
            string[] diz= File.ReadAllLines("Dizionario.txt");

            for(int i = 0; i < diz.Length; i++)
            {
                if (!diz[i].Equals(word.ToLower()))
                {
                    return false;
                }
            }
            return true;
        }
        public bool ControlWord(string word)
        {
            bool result = Controll(word);
            if (result)
            {
                result = true;

            for(int i = 0; i < word.Length&&result; i++)
                {
                    result = false;
                    for(int j = 0; j < letters.Length&&!result; j++)
                    {
                        if (word[i] == letters[j])
                        {
                            result=true;
                        }
                    }
                }   

            return result;
            }
            else return result;
        }

        public override string ToString()
        {
            string result = "";
            for(int i=0;i<letters.Length;i++)
            {
                result += letters[i];
            }
            return result;
        }
    }
}

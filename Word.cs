using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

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
        string[] diz;

        public Word()
        {
            rnd = new Random();
            letters = new char[6];
            diz= File.ReadAllLines("Dizionario.txt");
            NewWord();
        }
        public void NewWord()
        {
            string vocali= "AEIOU";
            string consonanti="BCDFGHJKLMNPQRSTVWXYZ";

       
            for(int i=0;i<letters.Length;i++)
            {
                if(i==0||i==4||rnd.Next(100)<25)
                       letters[i] = vocali[rnd.Next(vocali.Length)];
                else 
                     letters[i] = consonanti[rnd.Next(consonanti.Length)];
             
            }
        }
        private bool Controll(string word)
        {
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
                        if (word[i].ToString().ToUpper() == letters[j].ToString())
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

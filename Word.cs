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
            string consonanti="BCDFGLMNPRSTVZ";

       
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
                if (diz[i].Trim().ToLower()==word.ToLower())
                {
                    return true;
                }
            }
            return false;
        }
        public bool ControlWord(string word)
        {
           if(word=="") return false;

           word=word.ToUpper();

           string disp=new string(letters);

           for(int i = 0; i < word.Length; i++)
            {
                int pos= disp.IndexOf(word[i]);
                if(pos==-1) return false;
                disp=disp.Remove(pos,1);
            }

            if(Controll(word)) return true;

            return false;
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

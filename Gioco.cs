using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordLetter
{
    public class Gioco
    {
        private int score;
        public int Score{get{return score;}set{if(value>=0)score=value;}}
        private int scoreWord;
        public int ScoreWord{get{return scoreWord;}set{if(value>=0)scoreWord=value;}}
        private Word word;
        public string Word{get{return word.ToString();}}
        private int turn;
        public int Turn{get{return turn;}}
        public const int TurniTotali=10;
        private bool skip;
        public bool Skip{get{return skip;}set{skip=value;}}

        public Gioco()
        {
            Score=0;
            ScoreWord=0;
            turn=0;
            skip=true;
            word=new Word();
        }
        public bool Finish()
        {
            return turn>=TurniTotali;
        }

        public void AddScore(int n)
        {
            score+=n;
        }
        private void NewWord()
        {
            word.NewWord();
        }
        public bool Game(string w)
        {
            w=w.Trim();
            bool correct = word.ControlWord(w);

            if (correct)
            {
                 AddScore(w.Length);
                 if(w.Length>=5)AddScore(3);
                 scoreWord++;
            }
            else
            {
                
                score -=5;
                if(score<0) score =0;
            }

            turn++;
            NewWord();
            return correct;
        }
    }
}


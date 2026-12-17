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

        public Gioco()
        {
            score=0;
            scoreWord=0;
            turn=0;
            word=new Word();
        }

        public void AddScore(int n)
        {
            score+=n;
        }
        private void NewWord()
        {
            word.NewWord();
        }
        public void Game(string w)
        {
            if (word.ControlWord(w))
            {
                 AddScore(w.Length);
                 scoreWord++;
            }
            else AddScore(-5);


            turn++;
            NewWord();
        }
    }
}


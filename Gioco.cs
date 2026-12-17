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

        public Gioco()
        {
            score=0;
        }
    }
}


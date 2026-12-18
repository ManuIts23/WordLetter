using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace WordLetter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Gioco gioco = new Gioco();
            Titolo();

            while (!gioco.Finish())
            {
                Console.WriteLine();
                Console.WriteLine($"Turno {gioco.Turn +1} /{Gioco.TurniTotali}");
                Console.WriteLine($"Lettere: {gioco.Word}");
                Console.Write("Inserisci parola: ");
                string parola=Console.ReadLine() ?? "";

                if(gioco.Game(parola))
                {
                    Console.WriteLine("GIUSTO");
                }
                else
                {
                    if (gioco.Skip)
                    {
                        Console.WriteLine("AVEVI UN SALTA - SEI STATO FORTUNATO");
                        gioco.Skip=false;
                    }
                    Console.WriteLine("SBAGLIATA -5");
                }
                
                Console.WriteLine($"Punti: {gioco.Score}");
            }

            Console.WriteLine();
            Console.WriteLine($"Parole trovate: {gioco.ScoreWord}");
            Console.WriteLine($"Punteggio finale {gioco.Score}");

            
        }
        static void Titolo()
        {
            Console.WriteLine("╔════════════════════════╗");
            Console.WriteLine("║       WORDLETTER       ║");
            Console.WriteLine("╚════════════════════════╝");
            
        }

        static void Salva(int score,int scoreWord)
        {
            Console.Write("Inserire nome: ");
            string nome=Console.ReadLine()??"";

            string riga = score +"-"+nome+"-"+scoreWord;
            File.AppendAllLines("Record.txt",new string[]{riga});
          
        }
        static void Record()
        {
            string[] punteggi=File.ReadAllLines("Record.txt");

            Console.WriteLine();
            Console.WriteLine("=== CLASSIFICA ===");

            if (!File.Exists("Record.txt"))
            {
                Console.WriteLine("Nessun record trovato");
                return;
            }

            for(int i=0;i< punteggi.Length; i++)
            {
                for(int j = i + 1; j < punteggi.Length; j++)
                {
                    int a = int.Parse(punteggi[i].Split('-')[0]);
                    int b = int.Parse(punteggi[j].Split('-')[0]);

                    if (b > a)
                    {
                        string temp=punteggi[i];
                        punteggi[i]=punteggi[j];
                        punteggi[j]=temp;
                    }

                }
            }

            for(int i = 0; i < punteggi.Length && i < 5; i++)
            {
                string[] top=punteggi[i].Split('-');
                Console.WriteLine($"{i+1}° {top[1]} - punti={top[0]} - parole={top[2]} ");
            }

                
        }
    }
}
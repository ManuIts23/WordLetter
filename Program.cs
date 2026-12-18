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
                    Console.WriteLine("SBAGLIATA -5");
                }
                
                Console.WriteLine($"Punti: {gioco.Score}");
            }

            Console.WriteLine();
            Console.WriteLine($"Parole trovate: {gioco.ScoreWord}");
            Console.WriteLine($"Punteggio finale {gioco.Score}");
            Console.ReadLine();
            
        }
        static void Titolo()
        {
            Console.WriteLine("╔════════════════════════╗");
            Console.WriteLine("║       WORDLETTER       ║");
            Console.WriteLine("╚════════════════════════╝");
        }
    }
}
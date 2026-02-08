using System;
namespace eserciziFunzioni4
{
    internal class Program
    {
             static string RimuoviVocali(string testo)
             {
                string risultato = "";


                for (int i = 0; i < testo.Length; i++)
                {
                    char c = testo[i];

                    
                    if (c != 'a' && c != 'A' && c != 'e' && c != 'E' && c != 'i' && c != 'I' && c != 'o' && c != 'O' && c != 'u' && c != 'U')
                    {
                        risultato = risultato + c;
                    }
                }

                return risultato;
             }
             static void Main(string[] args)
             {
                Console.WriteLine("Progetto 4 Funzioni 08/02/2026");
                Console.WriteLine("Inserisci una frase:");
                string input = Console.ReadLine();
                string risultato = RimuoviVocali(input);               
                Console.WriteLine(risultato);
             }
        
    }
}
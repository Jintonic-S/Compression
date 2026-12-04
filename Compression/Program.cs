using System;

namespace Compression
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            CalculateurFrequence calculateurFrequence =  new CalculateurFrequence();

            string texte = "ENGRENAGE";

            var frequences = calculateurFrequence.CalculerFrequences(texte);

            foreach (var element in frequences)
            {
                Console.WriteLine($"{element.Key}: {element.Value}");
            }
        }
    }
}
using System.Collections.Generic;

namespace Compression
{
    public class CalculateurFrequence
    {
        public Dictionary<char, int> CalculerFrequences(string texte)
        {
            Dictionary<char, int> frequences = new Dictionary<char, int>();

            foreach (char caractere in texte)
            {
                if (frequences.ContainsKey(caractere))
                {
                    ++frequences[caractere];
                }
                else
                {
                    frequences.Add(caractere, 1);
                }
            }
            
            return frequences;
        }
    }
}
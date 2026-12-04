using System;

namespace Compression
{
    public class Node
    { 
        public char Caractere { get; set; }
        public int Frequence { get; set; }
        
        public Node Gauche { get; set; }
        public Node Droite { get; set; }

        public Node(char caractere, int frequence)
        {
            Caractere = caractere;
            Frequence = frequence;
        }
        
        public Node(Node gauche, Node droite)
        {
            Gauche = gauche;
            Droite = droite;
            Frequence = gauche.Frequence + droite.Frequence;
        }

        public bool SansEnfants()
        {
            return Gauche == null && Droite == null;
        }
    }
}
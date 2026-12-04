using System;
using System.Collections.Generic;

namespace Compression
{
    public class ArbreCompression
    {
        public Node Construire(Dictionary<char, int> frequences)
        {
            List<Node> nodes = new List<Node>();

            foreach (KeyValuePair<char, int> caractere in frequences)
            {
                Node nouveauNode = new Node(caractere.Key, caractere.Value);
                nodes.Add(nouveauNode);
            }

            return null;
        }
    }
}
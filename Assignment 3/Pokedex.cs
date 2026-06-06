using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    internal class Pokedex
    {
        private List<Pokemon> myPokedex = new List<Pokemon>();

        public void addToDex(Pokemon p)
        {
           myPokedex.Add(p);
        }

        public override string ToString()
        {
            string list_of_pokemon = "";
            foreach (Pokemon p in myPokedex)
            {
                list_of_pokemon += p.ToString() + "\n";
            }
            return list_of_pokemon;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedioUno
{
    internal class Jugador
    {
        private int vida;
        private int danioI;

        public int Vida { get => vida; set => vida -= value; }
        public int danio { get => danioI; set => danioI = value; }
        public Jugador(int vida, int danioI) 
        {
            this.vida = vida;
            this.danioI = danioI;

        }
    }
}

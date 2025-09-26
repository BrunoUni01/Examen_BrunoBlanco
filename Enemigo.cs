using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedioUno
{
    internal class Enemigo
    {
        private int vida;
        private int danioI;
        private bool vivo;
        public int Vida { get => vida; set => vida -= value; }
        public int danio { get => danioI; set => danioI = value; }
        public bool Vivo { get => vivo; set => vivo = value; }
        public Enemigo(int vida, int danioI) 
        {
            this.vida = vida;
            this.danioI = danioI;
            vivo = true;
        } 
    }
}

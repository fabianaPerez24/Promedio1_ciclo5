using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Promedio1.scripts
{
    internal class Jugador
    {
        public int vida;
        public int daño;
        List<Items> items;

        public Jugador(int x, int y)
        {
            vida = x;
            daño = y;
        }

        public void damage(int golpe)
        {
            vida -= golpe;
        }

        public int Atack()
        {
            return daño;
        }

        public bool Dead()
        {
            if (vida <= 0)
            {
                return false;
            }
            else return true;
        }

    }
}

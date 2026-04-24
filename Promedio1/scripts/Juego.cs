using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Promedio1.scripts
{
    internal class Juego
    {
        Jugador player;
        List<Enemigo> EnemyList = new List<Enemigo>();
        Enemigo test = new Enemigo(0, 0);
        public void CreateCharacter(int p1, int p2)
        {
            player = new Jugador(p1, p2);
        }
        public void CreateEnemy(int p1)
        {
            for (int i = 0; i < p1; i++)
            {
                EnemyList.Add(test);
            }
        }
        public void EnemyValor(int p1, int p2, int x)
        {
            for (int i = 0; i < EnemyList.Count; i++)
            {
                if (i == x)
                {
                 EnemyList[i] = new Enemigo(p1, p2);
                }
            }
        }
        public void Combate()
        {
            for (int i = 0; i < EnemyList.Count; i++) // revisamos si tenemos un enemigo muerto
            {
                if (EnemyList[i].Is_Dead() == false)
                {
                    EnemyList.RemoveAt(i);
                    i -= 1;
                }
            }
        }


        public void mostrar_Consola()
        {
            Escribir("-------------------------------------------------------------- \n");
            Escribir($"Player..... Vida: {player.vida} / Daño: {player.daño}\n");
            Escribir("-------------------------------------------------------------- \n");
        }



        public void Escribir(string text) 
        {
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(15);
            }
        }
    }
}

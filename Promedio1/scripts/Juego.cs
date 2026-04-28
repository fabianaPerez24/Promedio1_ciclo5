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
        Jugador _player;
        Random rand = new Random();
        List<Enemigo> EnemyList = new List<Enemigo>();
        Enemigo test = new Enemigo("",0, 0);
        public void CreateCharacter(string p1, int p2, int p3)
        {
            _player = new Jugador(p1, p2, p3);
        }
        public void CreateEnemy(int x, int p1,int p2)
        {
            for (int i = 0; i < x; i++)
            {
                EnemyList.Add(test);
                EnemyList[i] = new Enemigo("enemigo " + i, p1, p2);
            }
        }
        public bool Combate()
        {
            bool result = false;
            bool continueCombat =true;
            while (continueCombat)
            {
                if (EnemyList.Count == 0)
                {
                    continueCombat = false;
                    return true;
                }
                Console.WriteLine("Qué quieres hacer?");

                Escribir("1.- Huir \n");
                Escribir("2.- Atacarlos \n");

                Escribir("3.- Ver tus stats \n");
                int respuesta = int.Parse(Console.ReadLine());
                 switch (respuesta)
                {
                    case 1: continueCombat = false;
                        result = false;
                        Escribir("Escapaste");
                        FinishGame();
                        break;
                    case 2:
                        int numberEnemy = rand.Next(0, EnemyList.Count);
                        _player.PerformAttack(EnemyList[numberEnemy]);
                        mostrar_Enemystats(EnemyList[numberEnemy]);
                        if (EnemyList.Count == 0)
                        {
                            continueCombat = false;
                            result = true;
                        }
                        EnemyCombat();
                        break;
                    case 3:
                        mostrar_Consola();
                        break;
                }
            }
            return result;
        }
        void EnemyCombat()
        {
            int numberEnemy = rand.Next(0, EnemyList.Count);
            EnemyList[numberEnemy].PerformAttack(_player);
            Escribir("-------------------------------------------------------------- \n");
            Escribir($"El jugador..... recibió {EnemyList[numberEnemy].damage}\n");
            Escribir($"Tu vida actual es... {_player.life}\n");
            Escribir("-------------------------------------------------------------- \n");
        }
        public void mostrar_Consola()
        {
            Escribir("-------------------------------------------------------------- \n");
            Escribir($"Player..... Vida: {_player.life} / Daño: {_player.damage}\n");
            Escribir("-------------------------------------------------------------- \n");
        }
        public void mostrar_Enemystats(Enemigo enemigo)
        {
            Escribir("-------------------------------------------------------------- \n");
            Escribir($"El enemigo..... recibió {_player.damage}\n");

            Escribir($"La vida actual del enemigo es... {enemigo.life}\n");
            Escribir("-------------------------------------------------------------- \n");
            for (int i = 0; i < EnemyList.Count; i++) // revisamos si tenemos un enemigo muerto
            {
                if (EnemyList[i].Dead() == false)
                {
                    EnemyList.RemoveAt(i);
                    i -= 1;
                }
            }
        }
        public void Escribir(string text) 
        {
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(15);
            }
        }
        public void Ruta()
        {
            while (true)
            {
                Console.WriteLine("1.- Ir al castillo abandonado");
                Console.WriteLine("2.- Ir al bosque embrujado");
                Console.WriteLine("3.- Ir a la tierra de fuego");
                Console.WriteLine("4.- Ir al desierto");
                Console.WriteLine("5.- Ir a la ciudad");
                Console.WriteLine("6.- Ir a la caberna de mercenarios");
                Console.WriteLine("7.- Ir al muelle");
                Console.WriteLine("8.- Ir a la armeria");
                Console.WriteLine("9.- Ir a la fuente de poder");
                Console.WriteLine("10.- Ir a tu casa");

                int respuesta = int.Parse(Console.ReadLine());

                switch (respuesta)
                {
                    case 1:
                        Castillo();
                        break;
                    case 2:
                        Bosque();
                        break;
                    case 3:
                        Fuego();
                        break;
                    case 4:
                        Desierto();
                        break;
                    case 5:
                        Ciudad();
                        break;
                    case 6:
                        Caberna();
                        break;
                    case 7:
                        Muelle();
                        break;
                    case 8:
                        Armeria();
                        break;
                    case 9:
                        Fuente();
                        break;
                    case 10:
                        Casa();
                        break;
                }

            }
        }
        private void Castillo()
        {
            Escribir("Camino al castillo te encuentras con un perro lastimado en una trampa\n");
            Escribir("Qué quieres hacer? \n");
            while (true)
            {
                Escribir("1.- Ayudarlo \n");
                Escribir("2.- Atacarlo \n");

                Escribir("3.- Ver tus stats \n");


                int respuesta = int.Parse(Console.ReadLine());
                switch (respuesta)
                {
                    case 1:
                        Console.WriteLine("Ayudaste al perro, y en recompensa, sacude su cola y te guía hacía un arbol donde hay un tesoro enterrado!");
                        Console.WriteLine("Final bueno: tesoro enterrado!");
                        FinishGame();
                        break;
                    case 2:
                        Console.WriteLine("sacas tu espada para terminarlo, pero en eso, más perros salen del arbusto y te muerden.");
                        Console.WriteLine("Final malo: Karma");
                        FinishGame();
                        break;

                    case 3: mostrar_Consola(); 
                        break;
                }
            }
        }
        private void Bosque()
        {
            Console.WriteLine("decides ir al bosque...te aparecen 3 enemigos!!");
            CreateEnemy(3,20,5);
            Combate();
        }
        private void Fuego()
        {

        }
        private void Desierto()
        {

        }
        private void Ciudad()
        {

        }
        private void Caberna()
        {

        }
        private void Muelle()
        {

        }
        private void Armeria()
        {

        }
        private void Fuente()
        {

        }
        private void Casa()
        {

        }
        public void FinishGame()
        {
            Escribir("\n------------------------------------");
            Escribir("EL JUEGO HA TERMINADO.");
            Escribir("Presiona cualquier tecla para salir...");
            Escribir("------------------------------------n");
            Console.ReadKey();
        }
    }
}

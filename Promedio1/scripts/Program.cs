using Promedio1.scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Promedio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Juego game = new Juego();
            game.Escribir("bienvenido a este juego \n");
            game.Escribir("Crea tu personaje: \n");
            game.Escribir("introduce tu nombre: \n");

            int p1 = int.Parse(Console.ReadLine()); //p1 = 5

            game.Escribir("introduce tu daño: \n");
            int p2 = int.Parse(Console.ReadLine());
            if (p2 > 100) p2 = 0;

            game.CreateCharacter(p1, p2); // p1 = 5

            game.Escribir("Eres un caballero y estas en un viaje buscando un tesoro. Y tienes 10 opciones de calabozos: \n");
            p1 = int.Parse(Console.ReadLine()); 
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
            Console.WriteLine("Camino al castillo te encuentras con un perro lastimado en una trampa");
            Console.WriteLine("Qué quieres hacer?");
            while(true)
            {
                Console.WriteLine("1.- Ayudarlo");
                Console.WriteLine("2.- Atacarlo");    
                
            int respuesta = int.Parse(Console.ReadLine());
            switch (respuesta)
            {
                case 1:
                Console.WriteLine("Ayudaste al perro, y en recompensa, sacude su cola y te guía hacía un arbol donde hay un tesoro enterrado!");
                Console.WriteLine("Final bueno: tesoro enterrado!");
                 break;
                    case 2:
                        Console.WriteLine("sacas tu espada para terminarlo, pero en eso, más perros salen del arbusto y te muerden.");
                        Console.WriteLine("Final malo: Karma");
                        break;
            }
            }
        }
        private void Bosque()
        {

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

    }
}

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

            string p1 = (Console.ReadLine());

            game.Escribir("introduce tu vida: \n");
            int p2 = int.Parse(Console.ReadLine());
            if (p2 > 100) p2 = 0;

            game.Escribir("introduce tu daño: \n");
            int p3 = int.Parse(Console.ReadLine());
            if (p3 > 100) p3 = 0;

            game.CreateCharacter(p1, p2, p3); // p1 = 5

            game.Escribir("Eres un caballero y estas en un viaje buscando un tesoro. Y tienes 10 opciones de calabozos: \n");
            game.Ruta();
        }
    }
}
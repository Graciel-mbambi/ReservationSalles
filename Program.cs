using System;
using System.Text;

namespace ReservationSalles
{
    /// <summary>
    /// Point d'entrée du programme.
    /// On crée l'interface (la console) et on affiche le menu principal.
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            // Pour que les accents s'affichent bien dans la console
            Console.OutputEncoding = Encoding.UTF8;

            Interface interfaceConsole = new Interface();
            interfaceConsole.Demarrer();
        }
    }
}

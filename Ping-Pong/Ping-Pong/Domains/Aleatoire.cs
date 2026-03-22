using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Domains
{
    /// <summary>
    /// Classe statique contenant un générateur de nombres aléatoires pour l'ensemble de l'application.
    /// </summary>
    public static class Aleatoire
    {
        /// <summary>
        /// Instance unique de la classe Random utilisée pour générer des nombres aléatoires.
        /// </summary>
        public static Random nb = new Random();
    }
}


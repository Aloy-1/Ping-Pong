namespace Ping_Pong.Domains
{
    /// <summary>
    /// Classe représentant une partie de Ping Pong.
    /// Elle hérite de la classe <see cref="Information"/> et permet de stocker les informations spécifiques à une partie.
    /// </summary>
    public class Partie : Information
    {
        /// <summary>
        /// Constructeur par défaut de la classe <see cref="Partie"/>.
        /// Initialise les propriétés <see cref="idJoueur"/>, <see cref="niveau"/> et <see cref="score"/> à leurs valeurs par défaut.
        /// </summary>
        public Partie()
        {
            idJoueur = 0;    // Identifiant du joueur, initialisé à 0
            niveau = 0;      // Niveau de la partie, initialisé à 0
            score = "";      // Score de la partie, initialisé à une chaîne vide
        }
    }
}


using Ping_Pong.Domains;

namespace Ping_Pong.Repositories
{
    public interface IData
    {
        void Ajouter(Information info);
        bool Existe(int id);
        void Modifier(Joueur joueur);
        Joueur ObtenirJoueur(int id);
        List<Partie> ObtenirPartiesJoueur(int id);
        List<Information> ObtenirTous(bool joueur = true);
        void Supprimer(int id, bool joueur = true);
    }
}
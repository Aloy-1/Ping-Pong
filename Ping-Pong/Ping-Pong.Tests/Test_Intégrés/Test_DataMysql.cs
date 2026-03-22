using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;

namespace Ping_Pong.Tests.Test_Intégrés
{
    [TestClass]
    public class Test_DataMysql
    {
        [TestMethod]
        public void Test_CRUD()
        {
            #region Initialisation
            var joueur = new Joueur
            {
                Id = 0,
                Nom = "Tandji",
                Pseudonyme = "Ted"
            };

            var partie = new Partie
            {
                Id = 0,
                IdJoueur = 0,
                Niveau = 1,
                Score = "2 - 1"
            };
            var dataMysql = new DataMysql("Server=localhost;port=3306;Database=Ping-Pong;Uid=root;password=info");

            #endregion

            // Test Ajouter:
            dataMysql.Ajouter(joueur);
            partie.IdJoueur = joueur.Id; // lier la partie au joueur après l'ajout de celui-ci dans la Base de données.
            dataMysql.Ajouter(partie);


            var idJoueur = joueur.Id; // On le mémorise pour plus tard.
            var idPartie = partie.Id;

            

            #region Assertions
            Assert.AreNotEqual(0, joueur.Id);
            Assert.AreNotEqual(0, partie.Id);

            #endregion

            //Test Existe:
            bool existenceJoueur = dataMysql.Existe(joueur.Id);
            #region Assertions
            Assert.IsTrue(existenceJoueur);
            #endregion

            //Test ObtenirJoueur:

            var joueurLu = dataMysql.ObtenirJoueur(joueur.Id);

            #region Assertions

            // C'est important de donner des valeurs différentes à chaque propriété, afin de s'assurer que chaque valeur va à la bonne place.
            Assert.IsNotNull(joueurLu);
            Assert.AreEqual(idJoueur, joueurLu.Id);
            Assert.AreEqual("Tandji", joueurLu.Nom);
            Assert.AreEqual("Ted", joueurLu.Pseudonyme);
            #endregion

            //Test ObtenirPartiesJoueur:

            List<Partie> partieLu = dataMysql.ObtenirPartiesJoueur(idJoueur);
            #region Assertions

            Assert.IsNotNull(partieLu);
            Assert.AreEqual(1, partieLu.Count());

            #endregion

            //Test Modifier:

            joueur.Nom = "Wouaha";
            joueur.Pseudonyme = "WALTER";

            dataMysql.Modifier(joueur);
            #region Assertions

            Assert.AreEqual(idJoueur, joueur.Id);

            #endregion

            //Test ObtenirJoueur:
            joueurLu = dataMysql.ObtenirJoueur(joueur.Id);

            #region Assertions
            Assert.IsNotNull(joueurLu);
            Assert.AreEqual(joueur.Id, joueurLu.Id);
            Assert.AreEqual("Wouaha", joueurLu.Nom);
            Assert.AreEqual("WALTER", joueurLu.Pseudonyme);
            #endregion 



            // Est-ce-que quand un joueur est supprimé toutes ces parties sont supprimées avec lui.

            //Test Supprimer:

            dataMysql.Supprimer(idJoueur);
            dataMysql.Supprimer(idJoueur, false);

            joueurLu = dataMysql.ObtenirJoueur(idJoueur);
            partieLu = dataMysql.ObtenirPartiesJoueur(idJoueur);
            #region Assertions

            Assert.IsNull(joueurLu);
            Assert.AreEqual(0, partieLu.Count()); //Est-ce que ceci signifit bien qu'on Obtient bien aucune parties liées au joueur supprimer
            #endregion

            //Est ce que ce cas de suppression est possible: 
            //dataMysql.supprimer(idJoueur, false)

            //Pourquoi le prof n'éffectue pas un test pour la méthode ObtenirTous()
        }
    }

}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;
using Ping_Pong.Services;

namespace Ping_Pong.Tests.Test_Intégrés
{
    [TestClass]
    public class Test_JoueurService
    {
        [TestMethod]

        public void Test_CRUD()
        {
            #region Initialisation
            var joueur = new Joueur
            {
                Id = 0,
                Nom = "Walter",
                Pseudonyme = "TanWoua",
                EstNouveau = true
            };
            DataMemoire dataJoueur = new DataMemoire(); 

            var joueurService = new JoueurService(dataJoueur);
            Joueur ?joueurLu;
            #endregion

            //Test Sauvegarder:

            joueurService.Sauvegarder(joueur);

            #region Assertions
            Assert.AreEqual(3, joueur.Id);
            #endregion


            //Test ObtenirJoueur:

            joueurLu = joueurService.ObtenirJoueur(3);

            #region Assertions
            Assert.IsNotNull(joueurLu);
            Assert.AreEqual(3, joueurLu.Id);
            Assert.AreEqual("Walter", joueurLu.Nom);
            Assert.AreEqual("TanWoua", joueurLu.Pseudonyme);
            #endregion

            //Test Supprimer:

            joueurService.Supprimer(3);
            var liste2 = dataJoueur.ListeJoueur;
            joueurLu = joueurService.ObtenirJoueur(3);

            #region Assertions
            Assert.IsNull(joueurLu);
            #endregion
        }
    }
}

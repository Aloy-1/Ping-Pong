using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;
using Ping_Pong.Repositories;
using Ping_Pong.Services;

namespace Ping_Pong.Tests.Test_Intégrés
{
    [TestClass]
    public class Test_PartieService
    {
        [TestMethod]

        public void Test_CRUD()
        {
            #region Initialisation
            var partie = new Partie
            {
                Id = 4,
                IdJoueur = 2,
                Niveau = 1,
                Score = "1"
            };
            DataMemoire dataPartie = new DataMemoire();

            var partieService = new PartieService(dataPartie);
            #endregion

            //Test Sauvegarder:
            partieService.Sauvegarder(partie);

            #region
            List<Partie> parts = dataPartie.ListePartie;
            Assert.AreEqual(4, parts.Count());
            #endregion

            //Test ObtenirPartiesJoueur:
            var partieLu = partieService.ObtenirPartiesJoueur(partie.IdJoueur);
            #region
            Assert.IsNotNull(partieLu);
            Assert.AreEqual(2, partieLu.Count()); 
            #endregion

            //Test Supprimer:
            partieService.Supprimer(partie.IdJoueur);

            partieLu = partieService.ObtenirPartiesJoueur(partie.IdJoueur);
            #region
            Assert.AreEqual(0, partieLu.Count());
            #endregion
        }


    }
}

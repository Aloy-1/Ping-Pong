using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong.Tests.Test_Unitaires
{
    [TestClass]

    public class Test_RaquetteJoueur
    {
        [TestMethod]
        public void Test_New()
        {
            // Scénario
            RaquetteJoueur raquetteJoueur = new(); // Est ce qu'il y'a un problème avec cette facon d'instanciée?

            // Assertions
            Assert.IsNotNull(raquetteJoueur);
            Assert.AreEqual(15, raquetteJoueur.pic.Width);
            Assert.AreEqual(60, raquetteJoueur.pic.Height);
            
            Assert.AreEqual(Direction.Aucune, raquetteJoueur.DirectionVerticale);
            Assert.AreEqual(Direction.Aucune, raquetteJoueur.DirectionHorizontale);
            Assert.AreEqual(250, raquetteJoueur.pic.Top);
            Assert.AreEqual(73, raquetteJoueur.pic.Left);
            // TED: où est ce que tu implémentes ton enum role participant? en d'autre terme à quoi ca te sert.????????????????????????????????
        }


        [TestMethod]

        public void Test_Deplacer()
        {
            //Scénario
            RaquetteJoueur raquetteJoueur = new();
            raquetteJoueur.pic.Width = 15;
            raquetteJoueur.pic.Height = 60;
            raquetteJoueur.pic.Top = 250;
            raquetteJoueur.pic.Left = 120;
            raquetteJoueur.Vitesse = 20;
            raquetteJoueur.PointsJoueur = 0;
            raquetteJoueur.DirectionVerticale = Direction.Haut;
            raquetteJoueur.DirectionHorizontale = Direction.Aucune;

            //Test
            raquetteJoueur.Deplacer();

            //Assertions
            Assert.AreEqual(230, raquetteJoueur.pic.Top);
            Assert.AreEqual(120, raquetteJoueur.pic.Left);


            //Scénario
            raquetteJoueur.pic.Top = 480;
            raquetteJoueur.DirectionVerticale = Direction.Bas;

            //Test
            raquetteJoueur.Deplacer();

            //Assertions
            Assert.AreEqual(500, raquetteJoueur.pic.Top);
            Assert.AreEqual(120, raquetteJoueur.pic.Left);

            //Scénario
            raquetteJoueur.pic.Top = 150;
            raquetteJoueur.pic.Left = 150;
            raquetteJoueur.DirectionHorizontale = Direction.Aucune;
            raquetteJoueur.DirectionVerticale = Direction.Aucune;

            //Test 
            raquetteJoueur.Deplacer();

            //Assertions
            Assert.AreEqual(150, raquetteJoueur.pic.Top);
            Assert.AreEqual(150, raquetteJoueur.pic.Left);
        }


        [TestMethod]

        public void Test_DeplacerHorsLimites()
        {
            //Scénario
            RaquetteJoueur raquetteJoueur = new();
            raquetteJoueur.pic.Width = 15;
            raquetteJoueur.pic.Height = 60;
            raquetteJoueur.pic.Top = 0;
            raquetteJoueur.pic.Left = 0;
            raquetteJoueur.Vitesse = 20;
            raquetteJoueur.PointsJoueur = 0;
            raquetteJoueur.DirectionVerticale = Direction.Haut;
            raquetteJoueur.DirectionHorizontale = Direction.Aucune;

            //Test
            raquetteJoueur.Deplacer();
          

            //Post-assertions:
            Assert.AreEqual(0, raquetteJoueur.pic.Top);
            Assert.AreEqual(0, raquetteJoueur.pic.Left);


            //Scénario
            raquetteJoueur.pic.Top = 633;
            raquetteJoueur.pic.Left = 0;
            raquetteJoueur.DirectionVerticale = Direction.Bas;

            //Test
            raquetteJoueur.Deplacer();

            //Post-assertions:
            Assert.AreEqual(633, raquetteJoueur.pic.Top);
            Assert.AreEqual(0, raquetteJoueur.pic.Left);

        }

    }



}

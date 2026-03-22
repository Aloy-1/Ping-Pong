using Ping_Pong.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Tests.Test_Unitaires
{
    [TestClass]
    public class Test_Balle
    {
        [TestMethod]
        public void Test_New()
        {
            //scenario
            Balle balle = new Balle();

            // Assertions
            Assert.IsNotNull(balle);
            Assert.AreEqual(15, balle.pic.Width);
            Assert.AreEqual(15, balle.pic.Height);
            Assert.AreEqual(300, balle.pic.Left);
            Assert.AreEqual(500, balle.pic.Top);
            Assert.AreEqual(5, balle.Vitesse);
            Assert.AreEqual(Direction.Droite, balle.DirectionHorizontale);
            Assert.AreEqual(Direction.Haut, balle.DirectionVerticale);
            
        }

        [TestMethod]
        public void Test_Deplacer()
        {
            //Scénario
            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15; 
            balle.pic.Left = 300;
            balle.pic.Top = 620;
            balle.DirectionHorizontale = Direction.Droite;
            balle.DirectionVerticale = Direction.Bas;


            //Test
            balle.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Haut, balle.DirectionVerticale);
            Assert.AreEqual(Direction.Droite, balle.DirectionHorizontale);
            Assert.AreEqual(305, balle.pic.Left);
            Assert.AreEqual(615, balle.pic.Top);
            Assert.AreEqual(15, balle.pic.Width);
            Assert.AreEqual(15, balle.pic.Height);

            //Scénario
            balle.pic.Left = 100;
            balle.pic.Top = -5;
            balle.DirectionHorizontale = Direction.Droite;
            balle.DirectionVerticale = Direction.Haut;

            //Test
            balle.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Bas, balle.DirectionVerticale);
            Assert.AreEqual(Direction.Droite, balle.DirectionHorizontale);
            Assert.AreEqual(105, balle.pic.Left);
            Assert.AreEqual(0, balle.pic.Top);
            Assert.AreEqual(15, balle.pic.Width);
            Assert.AreEqual(15, balle.pic.Height);

            //Scénario
            balle.pic.Left = -5;
            balle.pic.Top = 100;
            balle.DirectionHorizontale = Direction.Gauche;
            balle.DirectionVerticale = Direction.Bas;

            //Test
            balle.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Droite, balle.DirectionHorizontale);
            Assert.AreEqual(Direction.Bas, balle.DirectionVerticale);
            Assert.AreEqual(0, balle.pic.Left);
            Assert.AreEqual(105, balle.pic.Top);
            Assert.AreEqual(15, balle.pic.Width);
            Assert.AreEqual(15, balle.pic.Height);


            //Scénario
            balle.pic.Left = 1020;
            balle.pic.Top = 100;
            balle.DirectionHorizontale = Direction.Droite;
            balle.DirectionVerticale = Direction.Bas;

            //Test
            balle.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Gauche, balle.DirectionHorizontale);
            Assert.AreEqual(Direction.Bas, balle.DirectionVerticale);
            Assert.AreEqual(1015, balle.pic.Left);
            Assert.AreEqual(105, balle.pic.Top);
            Assert.AreEqual(15, balle.pic.Width);
            Assert.AreEqual(15, balle.pic.Height);

        }

        //vérifier avec le prof si le test de cette fontion est vraiment pertinent
        [TestMethod]
        public void Test_Repositionner()
        {

        }

        [TestMethod]
        public void Test_RebondSelonLaVerticale()
        {

            //Initialisation
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();
            raquetteOrdinateur.pic.Width = 15;
            raquetteOrdinateur.pic.Height = 60;
            raquetteOrdinateur.pic.Left = 115;
            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15;
            balle.DirectionHorizontale = Direction.Droite;
            balle.pic.Left = 100;



            //Scénario
            raquetteOrdinateur.pic.Top= 100;
            balle.pic.Top = 140;
            balle.DirectionVerticale = Direction.Haut;

            //Test
            balle.RebondSelonLaVerticale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Bas, balle.DirectionVerticale);

            //Scénario
            raquetteOrdinateur.pic.Top = 100;
            balle.pic.Top = 110;
            balle.DirectionVerticale = Direction.Haut;

            //Test
            balle.RebondSelonLaVerticale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Haut, balle.DirectionVerticale);

            //Scénario
            raquetteOrdinateur.pic.Top = 100;
            balle.pic.Top = 140;
            balle.DirectionVerticale = Direction.Bas;

            //Test
            balle.RebondSelonLaVerticale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Haut, balle.DirectionVerticale);

            //Scénario
            raquetteOrdinateur.pic.Top = 100;
            balle.pic.Top = 110;
            balle.DirectionVerticale = Direction.Bas;

            //Test
            balle.RebondSelonLaVerticale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Bas, balle.DirectionVerticale);

        }
        [TestMethod]
        public void Test_RebondSelonLHorizontale()
        {
            //Initialisation:
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();
            raquetteOrdinateur.pic.Width = 15;
            raquetteOrdinateur.pic.Height = 60;
            raquetteOrdinateur.pic.Top = 50;
            raquetteOrdinateur.DirectionVerticale = Direction.Aucune;
            raquetteOrdinateur.Vitesse = 0;

            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15;
            balle.Vitesse = 15;
            balle.pic.Top = 60;

            //Scénario
            raquetteOrdinateur.pic.Left = 50;
            balle.pic.Left = 65;
            raquetteOrdinateur.DirectionHorizontale = Direction.Aucune;
            balle.DirectionHorizontale = Direction.Gauche;
           

            //Test
            balle.RebondSelonLHorizontale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Droite, balle.DirectionHorizontale);

            raquetteOrdinateur.pic.Left = 50;
            balle.pic.Left = 35;
            raquetteOrdinateur.DirectionHorizontale = Direction.Aucune;
            balle.DirectionHorizontale = Direction.Droite;


            //Test
            balle.RebondSelonLHorizontale(raquetteOrdinateur);

            //Assertions
            Assert.AreEqual(Direction.Gauche, balle.DirectionHorizontale);
        }
        
        [TestMethod]
        public void Test_VerifierCollision()
        {
            //Initialisation:
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();
            raquetteOrdinateur.pic.Width = 15;
            raquetteOrdinateur.pic.Height = 60;
            raquetteOrdinateur.pic.Top = 100;
            raquetteOrdinateur.pic.Left = 300;
            raquetteOrdinateur.DirectionHorizontale = Direction.Aucune;
            raquetteOrdinateur.DirectionVerticale = Direction.Aucune;
            
            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15;
            balle.DirectionVerticale = Direction.Haut;
            balle.DirectionHorizontale = Direction.Droite;

            //Scénario:
            raquetteOrdinateur.Vitesse = 25;
            balle.pic.Top = 110;
            balle.pic.Left = 300;
            balle.Vitesse = 10;

            // Test
            bool resultat = balle.VerifierCollision(raquetteOrdinateur);

            // Assertions:
            Assert.IsTrue(resultat);
            Assert.AreEqual(7, raquetteOrdinateur.Vitesse);
            Assert.AreEqual(100, balle.pic.Top);
            Assert.AreEqual(290, balle.pic.Left);


            //Scénario:
            raquetteOrdinateur.Vitesse = 25;
            balle.pic.Top = 200;
            balle.pic.Left = 350;

            // Test
            resultat = balle.VerifierCollision(raquetteOrdinateur);

            // Assertions:
            Assert.IsFalse(resultat);
            Assert.AreEqual(25, raquetteOrdinateur.Vitesse);
            Assert.AreEqual(200, balle.pic.Top);
            Assert.AreEqual(350, balle.pic.Left);

        }

    }
}

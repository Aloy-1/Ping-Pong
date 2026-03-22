using Ping_Pong.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ping_Pong.Tests
{
    [TestClass]
    public class Test_RaquetteOrdinateur
    {
        [TestMethod]
        public void Test_New()
        {
            //scenario
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();

            //Test
            Assert.IsNotNull(raquetteOrdinateur);
            Assert.AreEqual(316, raquetteOrdinateur.pic.Top);
            Assert.AreEqual(917, raquetteOrdinateur.pic.Left);
            Assert.AreEqual(0, raquetteOrdinateur.PointsOrdinateur);
            Assert.AreEqual(1, raquetteOrdinateur.NiveauOrdinateur);
            Assert.AreEqual(7, raquetteOrdinateur.Vitesse);

            //ne pas oublier le rôle:

        }
        [TestMethod]

        public void Test_ChangerDirectionEtPrecision()
        {
            //scenario
            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15;
            balle.pic.Left = 917;
            balle.pic.Top = 50;
            balle.Vitesse = 10;
            balle.DirectionHorizontale = Direction.Droite;
            balle.DirectionVerticale = Direction.Bas;
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();
            raquetteOrdinateur.pic.Width = 15;
            raquetteOrdinateur.pic.Height = 60;
            raquetteOrdinateur.pic.Top = 25;
            raquetteOrdinateur.pic.Left = 424;
            raquetteOrdinateur.Vitesse = 7;
            raquetteOrdinateur.PointsOrdinateur = 0;
            raquetteOrdinateur.NiveauOrdinateur = 1; //vérifier le rôle 

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);
            //Assertions
            Assert.AreEqual(Direction.Bas, raquetteOrdinateur.DirectionVerticale);


            //scenario
            balle.pic.Left = 512;
            balle.pic.Top = 50;
            raquetteOrdinateur.pic.Top = 80;
            raquetteOrdinateur.pic.Left = 917;

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Haut, raquetteOrdinateur.DirectionVerticale);
        }


            //vérifier s'il y'a d'autres test pour le changement de direction

        [TestMethod]

        public void Test_Precision()
        {
            //pour la precision

            //scenario
            RaquetteOrdinateur raquetteOrdinateur = new RaquetteOrdinateur();
            Balle balle = new Balle();
            balle.pic.Width = 15;
            balle.pic.Height = 15;
            raquetteOrdinateur.pic.Width = 15;
            raquetteOrdinateur.pic.Height = 60;
            balle.pic.Left = 913;
            balle.pic.Top = 15;
            balle.DirectionVerticale = Direction.Haut;
            raquetteOrdinateur.pic.Top = 11;
            raquetteOrdinateur.pic.Left = 917;
            raquetteOrdinateur.NiveauOrdinateur=1;

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Haut , raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(10 , raquetteOrdinateur.Vitesse);

            //scenario
            balle.pic.Left = 915;
            balle.pic.Top = 15;
            balle.DirectionVerticale = Direction.Bas;
            raquetteOrdinateur.pic.Top = 7;
            raquetteOrdinateur.pic.Left = 917;

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Bas, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(13, raquetteOrdinateur.Vitesse);

            //scenario
            balle.pic.Left = 917;
            balle.pic.Top = 25 ;
            balle.DirectionVerticale = Direction.Haut;
            raquetteOrdinateur.pic.Top = 25;
            raquetteOrdinateur.pic.Left = 917;

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Haut, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(16, raquetteOrdinateur.Vitesse);


            //scenario
            balle.pic.Left = 517;
            balle.pic.Top = 15;
            balle.DirectionHorizontale = Direction.Gauche;
            raquetteOrdinateur.pic.Top = 16;
            raquetteOrdinateur.pic.Left = 917;
            

            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Aucune, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(16, raquetteOrdinateur.Vitesse);

//Demander au prof si le fait d'avoir repris le même scénario afin de faire les tests est un problème

            //scenario

            raquetteOrdinateur.NiveauOrdinateur = 3;
            raquetteOrdinateur.Vitesse = 10;
            balle.pic.Left = 913;
            balle.pic.Top = 15;
            balle.DirectionVerticale = Direction.Bas;
            raquetteOrdinateur.pic.Top = 11;
            raquetteOrdinateur.pic.Left = 917;


            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Bas, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(13, raquetteOrdinateur.Vitesse);


            //scenario
            balle.pic.Left = 915;
            balle.pic.Top = 15;
            balle.DirectionVerticale = Direction.Haut;
            raquetteOrdinateur.pic.Top = 7;
            raquetteOrdinateur.pic.Left = 917 ;


            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Haut, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(13, raquetteOrdinateur.Vitesse);


            //scenario
            balle.pic.Left = 900 ;
            balle.pic.Top = 30;
            balle.DirectionVerticale = Direction.Bas;
            raquetteOrdinateur.pic.Top = 25;
            raquetteOrdinateur.pic.Left = 917;


            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Bas, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(11, raquetteOrdinateur.Vitesse);

            //scenario
            balle.pic.Left = 517;
            balle.pic.Top = 15;
            balle.DirectionHorizontale = Direction.Gauche;
            raquetteOrdinateur.pic.Top = 30;
            raquetteOrdinateur.pic.Left = 620;


            //Test
            raquetteOrdinateur.ChangerDirectionEtPrecision(balle);

            //Assertions
            Assert.AreEqual(Direction.Aucune, raquetteOrdinateur.DirectionVerticale);
            Assert.AreEqual(10, raquetteOrdinateur.Vitesse);
        }
    }  



}

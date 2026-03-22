using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ping_Pong.Domains;

namespace Ping_Pong.Tests.Test_Unitaires
{
    [TestClass]
    public class Test_RaquetteMilieu
    {
        [TestMethod]

        public void Test_New()
        {
            //scénario
            RaquetteMilieu raquetteMilieu = new RaquetteMilieu();

            //Assertions
            Assert.IsNotNull(raquetteMilieu);
            Assert.AreEqual(15, raquetteMilieu.pic.Width);

            Assert.AreEqual(60, raquetteMilieu.pic.Height); //

         

            Assert.AreEqual(Direction.Aucune, raquetteMilieu.DirectionHorizontale);
            Assert.AreEqual(Direction.Bas, raquetteMilieu.DirectionVerticale);
            Assert.AreEqual(505, raquetteMilieu.pic.Left);
            Assert.AreEqual(10, raquetteMilieu.Vitesse);
           

            //Ne pas oublier le rôle
            Assert.AreEqual(Role.obstacle, raquetteMilieu.role);
        }

        [TestMethod]

        public void Test_Deplacer_DansLesLimites_DeplacementEffectue()
        {

            //Initialisation
            RaquetteMilieu raquetteMilieu = new RaquetteMilieu();
            raquetteMilieu.pic.Height = 60;
            raquetteMilieu.pic.Width = 15;
            raquetteMilieu.Vitesse = 10;
            raquetteMilieu.DirectionHorizontale = Direction.Aucune;


            //scenario
            raquetteMilieu.pic.Top = 15;
            raquetteMilieu.pic.Left = 505;
     
            //Test          
            raquetteMilieu.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Bas, raquetteMilieu.DirectionVerticale);
            Assert.AreEqual(505, raquetteMilieu.pic.Left);
            Assert.AreEqual(25, raquetteMilieu.pic.Top);

            //scenario
            raquetteMilieu.pic.Top = 633;
            raquetteMilieu.pic.Left = 505;

            //Test          
            raquetteMilieu.Deplacer();

            //Assertions
            Assert.AreEqual(Direction.Haut, raquetteMilieu.DirectionVerticale);
            Assert.AreEqual(480, raquetteMilieu.pic.Left);
            Assert.AreEqual(623, raquetteMilieu.pic.Top);

        }


    }
}

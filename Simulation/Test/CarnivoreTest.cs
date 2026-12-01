using Class;
using Class.Entite;
using Microsoft.Xna.Framework;
using Simulation_etre_vivant.Class.Entite;
/*
 * Description: Ce fichier contient la classe Test de la classe Carnivore
 */
namespace Test
{
    [TestClass]
    public sealed class CarnivoreTest
    {
        [TestMethod]
        public void Clone_PixelPosition_NewCarnivoreAddedToList()
        {
            //ARRANGE
            PixelGeneric pixel = new PixelGeneric(new Vector2(0,0), Color.Blue);

            List<LivingBeing> being = new List<LivingBeing>
            {
                new Carnivore("animal", 10, pixel, 2, 1, 0, 2)
            };
            //ACT
            being.Add(being[0].Clone(being[0].Pixel.Position));

            //ASSERT
            Assert.AreEqual(2, being.Count);
            Assert.IsTrue(being[being.Count -1 ] is Carnivore);
        }
    }
}

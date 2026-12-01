using Class.Entite;
using Class;
using Microsoft.Xna.Framework;
/*
 * Description: Ce fichier contient la classe Test de la classe LivingBeing
 */

namespace Test;

[TestClass]
public class LivingBeingTest
{
    [TestMethod]
    public void Clone_PixelPosition_NewLivingBeingAddedToList()
    {
        //ARRANGE
        List<LivingBeing> livingBeings = new List<LivingBeing>
        {
            new LivingBeing("test", 10, new PixelGeneric(new Vector2(0,0), Color.Blue), 10)
        };

        //ACT
        livingBeings.Add(livingBeings[0].Clone(livingBeings[0].Pixel.Position));

        //ASSERT
        Assert.AreEqual(2, livingBeings.Count);
    }

    [TestMethod]
    public void Die_Die_PixelIsNull()
    {
        //ARRANGE
        LivingBeing livingBeing = new LivingBeing("test", 10, new PixelGeneric(new Vector2(0, 0), Color.Blue), 10);

        //ACT
        livingBeing.Die();

        //ASSERT
        Assert.IsNull(livingBeing.Pixel);
    }
}

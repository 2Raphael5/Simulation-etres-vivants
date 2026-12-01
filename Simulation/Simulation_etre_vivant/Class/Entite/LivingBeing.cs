using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Simulation_etre_vivant.Class.Entite;
/*
 * Description: Ce fichier contient la classe LivinBeing
 */

namespace Class.Entite
{
    public class LivingBeing : Block
    {
        public float Timer;
        public float TimeBeforeAction;
        public LivingBeing(string name, float life, PixelGeneric pixel, float time):base(name, pixel, life)
        {
            TimeBeforeAction = time;
        }

        /// <summary>
        /// Met à nul le pixel
        /// </summary>
        public void Die()
        {
            Pixel = null;
        }

        /// <summary>
        /// Renvoie une nouvelle instance de l'être vivant
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public override LivingBeing Clone(Vector2 position)
        {
            return new LivingBeing(Name, Life, new PixelGeneric(position, Pixel.Color), TimeBeforeAction);
        }
    }
}

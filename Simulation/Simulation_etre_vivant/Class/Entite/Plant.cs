using Microsoft.Xna.Framework;
/*
 * Ce fichier contient la classe Plant
 */

namespace Class.Entite
{
    public class Plant : LivingBeing
    {
        public Plant(string name, float life, PixelGeneric pixel, float time) : base(name, life, pixel, time)
        {
            Timer = time;
        }

        /// <summary>
        /// Renvoie une nouvelle instance de la plante
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public override LivingBeing Clone(Vector2 position)
        {
            return new Plant(Name, Life, new PixelGeneric(position, Pixel.Color), (int)TimeBeforeAction);
        }
    }
}

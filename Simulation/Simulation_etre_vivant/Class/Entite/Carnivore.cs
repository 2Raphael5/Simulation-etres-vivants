using Class;
using Class.Entite;
using Microsoft.Xna.Framework;
/*
 * Description: Ce fichier contient la classe Carnivore
 */

namespace Simulation_etre_vivant.Class.Entite
{
    public class Carnivore : Animal
    {
        public Carnivore(string name, float life, PixelGeneric pixel, float speed, float time, int nbChild, int nbMaxChild, float timerBeforeNextChild) : base(name, life, pixel, speed, time, nbChild, nbMaxChild, timerBeforeNextChild)
        {
        }
        /// <summary>
        /// Renvoie une nouvelle instance du carnivore
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public override LivingBeing Clone(Vector2 position)
        {
            Carnivore carnivore = new Carnivore(Name, Life, new PixelGeneric(position, Pixel.Color), Speed, TimeBeforeAction, 0, NbMaxChild, TimerBeforeNextChild);
            carnivore.Timer = this.Timer;
            return carnivore;
        }
    }
}

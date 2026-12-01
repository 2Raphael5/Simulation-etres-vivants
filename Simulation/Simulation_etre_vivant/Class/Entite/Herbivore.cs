using Class;
using Class.Entite;
using Microsoft.Xna.Framework;
/*
 * Description: Ce fichier contient la classe Herbivore
 */

namespace Simulation_etre_vivant.Class.Entite
{
    public class Herbivore : Animal
    {
        public Point Goal;
        public Herbivore(string name, float life, PixelGeneric pixel, float speed, float time, int nbChild, int nbMaxChild, float timerBeforeNextChild) : base(name, life, pixel, speed, time, nbChild, nbMaxChild, timerBeforeNextChild)
        {
        }
        /// <summary>
        /// Définie un point d'objectif
        /// </summary>
        /// <param name="goal"></param>
        public void DefineGoal(Point goal)
        {
            Goal = goal;
        }

        /// <summary>
        /// Renvoie une nouvelle instance de la classe herbivore
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public override LivingBeing Clone(Vector2 position)
        {
            Herbivore herbivore = new Herbivore(Name, Life, new PixelGeneric(position, Pixel.Color), Speed, TimeBeforeAction, 0, NbMaxChild, TimerBeforeNextChild);
            herbivore.DefineGoal(Goal);
            herbivore.Timer = this.Timer;
            return herbivore;
        }
    }
}

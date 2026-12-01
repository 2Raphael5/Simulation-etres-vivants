using System;
using Microsoft.Xna.Framework;
/*
 * Description: Ce fichier contien la classe Animal
 */

namespace Class.Entite
{
    public class Animal : LivingBeing
    {
        public float Speed;
        public float MaxDistanceStep;
        public float TimerBeforeNextChild;
        public float ChildTimer;
        public int NbChild;
        public int NbMaxChild;

        public Animal(string name, float life, PixelGeneric pixel, float speed, float time, int nbChild, int nbMaxChild, float timerBeforeNextChild) : base(name, life, pixel, time)
        {
            Speed = speed;
            NbChild = nbChild;
            NbMaxChild = nbMaxChild;
            TimerBeforeNextChild = timerBeforeNextChild;
            ChildTimer = 0;
        }
        /// <summary>
        /// Diminue la vie et augmente le timer à chaque itération
        /// </summary>
        public virtual void Update()
        {
            Life--;
            ChildTimer++;
        }

        /// <summary>
        /// Renvoie une nouvelle instance de l'animal
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public override LivingBeing Clone(Vector2 position)
        {
            Animal animal = new Animal(Name, Life, new PixelGeneric(position, Pixel.Color), Speed, TimeBeforeAction, 0, NbMaxChild, TimerBeforeNextChild);
            animal.Timer = this.Timer;
            return animal;
        }
    }
}
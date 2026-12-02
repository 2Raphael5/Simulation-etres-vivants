using Class;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

/*
 * Description: Fichier contenant la classe qui gère la souris
 */

namespace Simulation_etre_vivant.Class.Input
{
    public class MouseInputManager
    {
        MouseState _previous;
        MouseState _current;

        Vector2 Position;

        /// <summary>
        /// Enregistre les dernière actions du joueur
        /// </summary>
        /// <param name="gameTime"></param>
        /// <param name="currentState"></param>
        public void Update(GameTime gameTime, MouseState currentState)
        {
            _previous = _current;
            _current = currentState;
            Position.X = _current.X;
            Position.Y = _current.Y;
        }

        /// <summary>
        /// Vérifie si le clique gauche de la souris est appuyé
        /// </summary>
        /// <returns></returns>
        public bool LeftMouseDown()
        {
            if (_current.LeftButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Retourne la position de la souris
        /// </summary>
        /// <returns></returns>
        public Vector2 GetMousePosition()
        {
            return new Vector2(Position.X, Position.Y);
        }
    }
}

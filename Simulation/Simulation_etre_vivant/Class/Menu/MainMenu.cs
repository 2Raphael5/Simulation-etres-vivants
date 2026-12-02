using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
/*
 * Description: Fichier contenant la classe MainMenu
 */

namespace Class
{
    public class MainMenu
    {
        private readonly string[] _options = { "Play", "Quit" };
        private int _selectedIndex = 0;
        public int SelectedIndex => _selectedIndex;
        /// <summary>
        /// Affiche en sélectionné l'élément du menu qui l'est
        /// </summary>
        /// <param name="_inputAction"></param>
        public void Update(InputManager _inputAction)
        {
            if (_inputAction.IsJustPressed(InputAction.MoveUp))
            {
                _selectedIndex++;
                if (_selectedIndex >= _options.Length)
                {
                    _selectedIndex = 0;
                }
            }
            if (_inputAction.IsJustPressed(InputAction.MoveDown))
            {
                _selectedIndex--;
                if (_selectedIndex < 0)
                {
                    _selectedIndex = _options.Length - 1;
                }
            }
        }

        /// <summary>
        /// Vérifie si l'utilisateur à appuyé sur la touche "confirmer"
        /// </summary>
        /// <param name="_input"></param>
        /// <returns></returns>
        public bool IsConfirmed(InputManager _input)
        {
            return _input.IsJustPressed(InputAction.Confirm);
        }

        /// <summary>
        /// Déssine l'écran d'accueil
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="font"></param>
        /// <param name="startPosition"></param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Vector2 startPosition)
        {
            for (int i = 0; i < _options.Length; i++)
            {
                Color color = (i == _selectedIndex) ? Color.Yellow : Color.Black;
                Vector2 position = startPosition + new Vector2(0, i * 40);
                spriteBatch.DrawString(font, _options[i], position, color);
            }
        }

    }
}

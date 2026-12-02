using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
namespace Class.Input;

/*
 * Description: Fichier contenant la classe gérand les touches du claviers
 */
public class KeyboardInputManager
{
    private KeyboardState _previous = new KeyboardState();
    private KeyboardState _current = new KeyboardState();
    /// <summary>
    /// Enregistre les dernière actions du joueur
    /// </summary>
    /// <param name="gameTime"></param>
    /// <param name="currentState"></param>
    public void Update(GameTime gameTime, KeyboardState currentState)
    {
        _previous = _current;
        _current = currentState;
    }

    /// <summary>
    /// Vérifie si un bouton est préssé
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public bool IsJustPressed(Keys key)
    {
        return _current.IsKeyDown(key) && !_previous.IsKeyDown(key);
    }

    /// <summary>
    /// Vérifie si un bouton est appuyé
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public bool IsDown(Keys key)
    {
        return _current.IsKeyDown(key);
    }
}
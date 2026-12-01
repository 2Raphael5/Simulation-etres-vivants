using Class.Entite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Simulation_etre_vivant;
using Simulation_etre_vivant.Class.Entite;
using Color = Microsoft.Xna.Framework.Color;
using SpriteBatch = Microsoft.Xna.Framework.Graphics.SpriteBatch;
/*
 * Description: Ce fichier contient la classe HUD qui permet d'afficher 
 */

namespace Class
{
    public class Hud
    {
        private readonly SpriteFont Font;
        public Hud(SpriteFont font)
        {
            Font = font;
        }
        /// <summary>
        /// Affiche l'élément sélectionné ainsi que les informations pour pouvoir utilisé la simulation
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="selected"></param>
        /// <param name="color"></param>
        /// <param name="game"></param>
        public void DrawHUD(SpriteBatch spriteBatch, Block selected, Color color, Game1 game)
        {            
            spriteBatch.DrawString(Font, $"<-- {selected.Name} -->", new Vector2(0, 0), color);
            spriteBatch.DrawString(Font, $"Q: Accelerate", new Vector2(game.Window.ClientBounds.Width-100, 0), color);

        }

    }
}

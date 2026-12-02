using Class.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

/*
 * Description: Fichier contenant la classe PixelGeneric
 */

namespace Class
{
    public class PixelGeneric
    {
        public Vector2 Position;
        public Color OriginalColor;
        public Color Color;
        public int Height = 10;
        public int Width = 10;

        public PixelGeneric(Vector2 position, Color color)
        {
            Position = position;
            Color = color;
            OriginalColor = color;
        }

        /// <summary>
        /// Déssine un rectangle
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="thickness"></param>
        public void DrawRectangle(SpriteBatch spriteBatch, int thickness = 10)
        {
            Rectangle rect = new((int)Position.X, (int)Position.Y, Width, Height);
            PrimitiveRenderer.DrawRectangle(spriteBatch, rect, Color, thickness);
        }
    }
}

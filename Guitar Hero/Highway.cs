using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Guitar_Hero
{
    internal class Highway
    {
        private Vector2 topLeft = new Vector2(450, 100);

        private Vector2 topRight = new Vector2(750, 100);

        private Vector2 bottomLeft = new Vector2(250, 650);

        private Vector2 bottomRight = new Vector2(950, 650);


        //private BasicEffect effect;

        private Texture2D pixel;






        public void LoadContent(GraphicsDevice graphicsDevice)
        {
            pixel = new Texture2D(graphicsDevice, 1, 1);

            pixel.SetData(new[] { Color.White });
        }

        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            float length = Vector2.Distance(start, end);

            float rotation = MathF.Atan2(
                end.Y - start.Y,
                end.X - start.X
            );

            spriteBatch.Draw(
                pixel,
                start,
                null,
                color,
                rotation,
                Vector2.Zero,
                new Vector2(length, thickness),
                SpriteEffects.None,
                0f
            );
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            for (int i = 0; i <= 100; i++)
            {
                float amount = i / 100f;

                Vector2 left = Vector2.Lerp(topLeft, bottomLeft, amount);
                Vector2 right = Vector2.Lerp(topRight, bottomRight, amount);

                DrawLine(spriteBatch, left, right, Color.DarkSlateGray, 5f);

            }

            for (int i = 0; i <= 5; i++)
            {
                float amount = i / 5f;
                Vector2 start = Vector2.Lerp(topLeft, topRight, amount);
                Vector2 end = Vector2.Lerp(bottomLeft, bottomRight, amount);
                DrawLine(spriteBatch, start, end, Color.LightGray, 2f);

            }

            for (int i = 1; i <= 9; i++)
            {
                float amount = i / 10f;

                Vector2 left = Vector2.Lerp(
                    topLeft, bottomLeft, amount);

                Vector2 right = Vector2.Lerp(
                    topRight, bottomRight, amount);

                DrawLine(spriteBatch, left, right,
                    Color.Gray, 2f);
            }
            spriteBatch.End();


        }
    }
}

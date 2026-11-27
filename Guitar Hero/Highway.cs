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
    public class Highway
    {

        private int fretButtonWidth = 80;
        private int fretButtonHeight = 80;

        private float fretOffsetY = 60f;
        private float fretSpacing = 1f;

        private int columns = 5;
        private int rows = 3;

        private int buttonWidth;
        private int buttonHeight;

        private Texture2D _highwayTexture;
        private Texture2D _fretSheet;

        private Vector2 topLeft = new Vector2(450, 100);
        private Vector2 topRight = new Vector2(750, 100);

        private Vector2 bottomLeft = new Vector2(250, 650);
        private Vector2 bottomRight = new Vector2(950, 650);

        
        //private BasicEffect effect;

        private Texture2D pixel;

    

        public Highway(Texture2D highwayTexture, Texture2D fretSheet)
        {
            _highwayTexture = highwayTexture;
            _fretSheet = fretSheet;
        }


        public void LoadContent(GraphicsDevice graphicsDevice)
        {
            pixel = new Texture2D(graphicsDevice, 1, 1);

            pixel.SetData(new[] { Color.White });

            buttonWidth = _fretSheet.Width / columns;
            buttonHeight = _fretSheet.Height / rows;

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
        private void DrawFrets(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < 5; i++)
            {
                // Find the centre of each lane
                float amount = (i + 0.5f) / 5f;

                // Adjust spacing between the buttons
                float fretSpacing = 0.95f;
                amount = 0.5f + (amount - 0.5f) * fretSpacing;

                float x = MathHelper.Lerp(
                    bottomLeft.X,
                    bottomRight.X,
                    amount
                );

                // Position and size of the fret button
                int fretWidth = 135;
                int fretHeight = 100;
                float fretOffsetY = 75f;

                Rectangle fretRect = new Rectangle(
                    (int)(x - fretWidth / 2f),
                    (int)(bottomLeft.Y - fretOffsetY),
                    fretWidth,
                    fretHeight
                );

                // Select the correct column and row
                int column = i;
                int row = 0;

                Rectangle sourceRect = new Rectangle(
                    column * _fretSheet.Width / columns,
                    row * _fretSheet.Height / rows,
                    (column + 1) * _fretSheet.Width / columns
                        - column * _fretSheet.Width / columns,
                    (row + 1) * _fretSheet.Height / rows
                        - row * _fretSheet.Height / rows
                );

                // Draw the selected button
                spriteBatch.Draw(
                    _fretSheet,
                    fretRect,
                    sourceRect,
                    Color.White
                );
            }
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(
                samplerState: SamplerState.LinearClamp
            );

            int strips = 100;

            for (int i = 0; i < strips; i++)
            {
                float amount1 = i / (float)strips;
                float amount2 = (i + 1) / (float)strips;

                Vector2 left1 = Vector2.Lerp(topLeft, bottomLeft, amount1);
                Vector2 right1 = Vector2.Lerp(topRight, bottomRight, amount1);

                Vector2 left2 = Vector2.Lerp(topLeft, bottomLeft, amount2);
                Vector2 right2 = Vector2.Lerp(topRight, bottomRight, amount2);

                float width = Vector2.Distance(left1, right1);
                float height = Vector2.Distance(left1, left2);

                Rectangle source = new Rectangle(
                    0,
                    (int)(amount1 * _highwayTexture.Height),
                    _highwayTexture.Width,
                    Math.Max(1, (int)(amount2 * _highwayTexture.Height) -
                                 (int)(amount1 * _highwayTexture.Height))
                );

                Rectangle destination = new Rectangle(
                    (int)left1.X,
                    (int)left1.Y,
                    (int)width,
                    (int)height + 1
                );

                spriteBatch.Draw(
                    _highwayTexture,
                    destination,
                    source,
                    Color.White
                );
            }

            DrawFrets(spriteBatch);
            spriteBatch.End();
        }
    }
}

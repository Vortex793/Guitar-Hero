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

        private int[] fretRows = new int[5];

        private Viewport viewport;

        private int fretButtonWidth = 100;
        private int fretButtonHeight = 102;

        private float fretOffsetY = 60f;
        private float fretSpacing = 1f;

        private int columns = 5;
        private int rows = 3;

        private int buttonWidth;
        private int buttonHeight;

        private float scrollPosition = 0f;
        private float scrollSpeed = -300f;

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
        public void Update(GameTime gameTime)
        {


            for (int i = 0; i < 5; i++)
            {
                if (hitFlashTimers[i] > 0)
                {
                    hitFlashTimers[i] -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                }
            }

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            scrollPosition += scrollSpeed * deltaTime;

            int textureHeight = _highwayTexture.Height;

            scrollPosition %= textureHeight;

            if (scrollPosition < 0)
            {
                scrollPosition += textureHeight;
            }
        }
        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            float length = Vector2.Distance(start, end);

            float rotation = MathF.Atan2(end.Y - start.Y, end.X - start.X);

            spriteBatch.Draw(pixel, start, null, color, rotation, Vector2.Zero, new Vector2(length, thickness), SpriteEffects.None, 0f);
        }

        public void SetPosition(Viewport viewport)
        {
            this.viewport = viewport;
            float screenWidth = viewport.Width;
            float screenHeight = viewport.Height;

            float centreX = screenWidth / 2f;

           
            float topY = screenHeight * 0.43f;

           
            float bottomY = screenHeight;

           
            float highwayTopWidth = screenWidth * 0.14f;

            float highwayBottomWidth = screenWidth * 0.46f;

            topLeft = new Vector2(centreX - highwayTopWidth / 2f, topY);
            topRight = new Vector2(centreX + highwayTopWidth / 2f, topY );
            bottomLeft = new Vector2(centreX - highwayBottomWidth / 2f, bottomY);
            bottomRight = new Vector2(centreX + highwayBottomWidth / 2f, bottomY);
        }

        public void SetFretPressed(int index, bool pressed)
        {
            fretRows[index] = pressed ? 1 : 0;
        }
        private float[] hitFlashTimers = new float[5];

        public void SetFretHit(int index)
        {
            if (index < 0 || index >= 5)
                return;

            hitFlashTimers[index] = 0.15f;
        }
        private void DrawFrets(SpriteBatch spriteBatch)
        {
            // Vertical position of the fret buttons
            float fretY = viewport.Height * 0.885f;

            // Find how far down the highway the buttons are
            float amountY = (fretY - topLeft.Y) /
                            (bottomLeft.Y - topLeft.Y);

            // Calculate highway edges at this height
            float leftX = MathHelper.Lerp(topLeft.X, bottomLeft.X, amountY);

            float rightX = MathHelper.Lerp(topRight.X, bottomRight.X, amountY);

            // Scale button dimensions with screen resolution
            float buttonWidth = viewport.Width * 0.080f;
            float buttonHeight = viewport.Height * 0.06f;

            int sourceButtonWidth = _fretSheet.Width / columns;
            int sourceButtonHeight = _fretSheet.Height / rows;

            for (int i = 0; i < 5; i++)
            {
                // Find the centre of each lane
                float laneAmount = (i + 0.5f) / 5f;

                float x = MathHelper.Lerp(leftX, rightX, laneAmount);

                Rectangle fretRect = new Rectangle((int)(x - buttonWidth / 2f), (int)(fretY - buttonHeight / 2f), (int)buttonWidth, (int)buttonHeight);

                // Select spritesheet column and row
                int column = i;
                int row;

                if (hitFlashTimers[i] > 0)
                    row = 2;
                else if (fretRows[i] == 1)
                    row = 1;
                else
                    row = 0;

                Rectangle sourceRect = new Rectangle(column * sourceButtonWidth, row * sourceButtonHeight, sourceButtonWidth, sourceButtonHeight);

                spriteBatch.Draw(_fretSheet, fretRect, sourceRect, Color.White);
            }
        }

        public Vector2 GetLaneCenter(int fret, float y)
        {
            float amountY = (y - topLeft.Y) /
                            (bottomLeft.Y - topLeft.Y);

            float leftX = MathHelper.Lerp(
                topLeft.X,
                bottomLeft.X,
                amountY
            );

            float rightX = MathHelper.Lerp(
                topRight.X,
                bottomRight.X,
                amountY
            );

            float laneWidth = (rightX - leftX) / 5f;

            float centerX = leftX + laneWidth * (fret + 0.5f);

            return new Vector2(centerX, y);
        }
        public float GetLaneWidth(float y)
        {
            float amountY = (y - topLeft.Y) /
                            (bottomLeft.Y - topLeft.Y);

            amountY = MathHelper.Clamp(amountY, 0f, 1f);

            float leftX = MathHelper.Lerp(
                topLeft.X,
                bottomLeft.X,
                amountY
            );

            float rightX = MathHelper.Lerp(
                topRight.X,
                bottomRight.X,
                amountY
            );

            return (rightX - leftX) / 5f;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(samplerState: SamplerState.LinearClamp);

            int strips = 400;

            int textureHeight = _highwayTexture.Height;
            int textureWidth = _highwayTexture.Width;

            for (int i = 0; i < strips; i++)
            {
                float amount1 = i / (float)strips;
                float amount2 = (i + 1) / (float)strips;

                // Calculate trapezoid positions
                Vector2 left1 = Vector2.Lerp(topLeft, bottomLeft, amount1);
                Vector2 right1 = Vector2.Lerp(topRight, bottomRight, amount1);

                Vector2 left2 = Vector2.Lerp(topLeft, bottomLeft, amount2);
                Vector2 right2 = Vector2.Lerp(topRight, bottomRight, amount2);

                float width = Vector2.Distance(left1, right1);
                float height = Vector2.Distance(left1, left2);

                // Calculate scrolling texture coordinates
                int sourceY = (int)(amount1 * textureHeight + scrollPosition) % textureHeight;

                int sourceHeight = Math.Max(1, (int)(amount2 * textureHeight) - (int)(amount1 * textureHeight));

                // Prevent source rectangle from going outside the texture
                if (sourceY + sourceHeight > textureHeight)
                {
                    sourceHeight = textureHeight - sourceY;
                }

                Rectangle source = new Rectangle(0, sourceY, textureWidth, sourceHeight);

                Rectangle destination = new Rectangle((int)left1.X, (int)left1.Y, (int)width, (int)height + 1);

                spriteBatch.Draw(_highwayTexture, destination, source, Color.White);
            }

            DrawFrets(spriteBatch);

            spriteBatch.End();
        }
    }
}

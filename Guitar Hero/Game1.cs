using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Guitar_Hero
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Highway highway;

        Texture2D highwayTexture;

        Texture2D[] fretTextures = new Texture2D[5];

        Texture2D fretSheet;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            _graphics.IsFullScreen = true;

            _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.ApplyChanges();
            //Highway highway = new Highway(highwayTexture);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            highwayTexture = Content.Load<Texture2D>("spiderHighway");

            fretSheet = Content.Load<Texture2D>("fretSheet");
            //fretTextures[0] = Content.Load<Texture2D>("GreenFret");
            //fretTextures[1] = Content.Load<Texture2D>("RedFret");
            //fretTextures[2] = Content.Load<Texture2D>("YellowFret");
            //fretTextures[3] = Content.Load<Texture2D>("BlueFret");
            //fretTextures[4] = Content.Load<Texture2D>("OrangeFret");

            highway = new Highway(highwayTexture, fretSheet);
            
            highway.LoadContent(GraphicsDevice);


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Blue);

            // TODO: Add your drawing code here
            highway.Draw(_spriteBatch);
            base.Draw(gameTime);
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

namespace Guitar_Hero
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Highway highway;

        Texture2D highwayTexture;

        Texture2D[] fretTextures = new Texture2D[5];

        private Texture2D noteTexture;
        private NoteRenderer noteRenderer;
        private List<ChartNote> testNotes;

        private List<ChartNote> activeNotes;
        Texture2D fretSheet;
        GamePadState currentGamePadState, oldGamePadState;
        Texture2D ghScreenshot;
        Rectangle window;



        private SongManager songManager;





        private System.Diagnostics.Stopwatch songClock =
    new System.Diagnostics.Stopwatch();

        private double songTimeMs = 0;

        private float noteScrollSpeed = 300f;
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

            songManager = new SongManager();

            songManager.LoadSongs();

            window = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            base.Initialize();
        }


        protected override void LoadContent()
        {

            Debug.WriteLine("========== LOADCONTENT STARTED ==========");

            Debug.WriteLine("========== MIDI TEST STARTED ==========");

            string midiPath = Path.Combine(
                AppContext.BaseDirectory,
                "Content",
                "Songs",
                "MTAF",
                "notes.mid"
            );
            activeNotes = MidiLoader.LoadGuitar(midiPath,Difficulty.Expert);

            Debug.WriteLine($"Loaded {activeNotes.Count} Expert notes");
            Debug.WriteLine($"MIDI path: {midiPath}");
            Debug.WriteLine($"File exists: {File.Exists(midiPath)}");

            try
            {
                MidiInspector.InspectGuitarDifficulties(midiPath);
                Debug.WriteLine("MIDI INSPECTION FINISHED");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MIDI ERROR: {ex}");
            }

            // Your existing LoadContent code goes below here
            _spriteBatch = new SpriteBatch(GraphicsDevice);


            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            highwayTexture = Content.Load<Texture2D>("spiderHighway");

            fretSheet = Content.Load<Texture2D>("fretSheet");
            //fretTextures[0] = Content.Load<Texture2D>("GreenFret");
            //fretTextures[1] = Content.Load<Texture2D>("RedFret");
            //fretTextures[2] = Content.Load<Texture2D>("YellowFret");
            //fretTextures[3] = Content.Load<Texture2D>("BlueFret");
            //fretTextures[4] = Content.Load<Texture2D>("OrangeFret");

            ghScreenshot = Content.Load<Texture2D>("ghScreenshot2");

            highway = new Highway(highwayTexture, fretSheet);

            highway.LoadContent(GraphicsDevice);

            highway.SetPosition(GraphicsDevice.Viewport);

            noteTexture = Content.Load<Texture2D>("notes");

            noteRenderer = new NoteRenderer(noteTexture);


            // Load songs and their MIDI notes
            songManager = new SongManager();
            songManager.LoadSongs();

            // Print loaded notes in the Output window
            foreach (Song song in songManager.Songs)
            {
                System.Diagnostics.Debug.WriteLine($"Song: {song.Name}");

                foreach (ChartNote note in song.Notes)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Fret: {note.Fret}, " +
                        $"Time: {note.TimeMs}, " +
                        $"Sustain: {note.SustainMs}"
                    );
                }


                //string midiPath = Path.Combine(AppContext.BaseDirectory, "Content", "Songs", "MTAF", "notes.mid");



                //Debug.WriteLine("========== MIDI TEST ==========");
                //Debug.WriteLine($"MIDI path: {midiPath}");
                //Debug.WriteLine($"File exists: {File.Exists(midiPath)}");

                //try
                //{
                //    MidiInspector.Inspect(midiPath);
                //    Debug.WriteLine("MIDI INSPECTION FINISHED");
                //}
                //catch (Exception ex)
                //{
                //    Debug.WriteLine($"MIDI ERROR: {ex}");
                //}
                //Debug.WriteLine("MIDI INSPECTION FINISHED");

                // Create five test notes
                testNotes = new List<ChartNote>();

                for (int i = 0; i < 5; i++)
                {
                    testNotes.Add(new ChartNote(i, 0, 0));
                }

            }

            songClock.Start();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            oldGamePadState = currentGamePadState;
            currentGamePadState = GamePad.GetState(PlayerIndex.One);
            //GREEN
            if (currentGamePadState.Buttons.A == ButtonState.Pressed && oldGamePadState.Buttons.A == ButtonState.Released)
            {
                // Handle A button press
                highway.SetFretPressed(0, true);
            }
            if (currentGamePadState.Buttons.A == ButtonState.Released)
            {
                highway.SetFretPressed(0, false);
            }

            //RED
            if (currentGamePadState.Buttons.B == ButtonState.Pressed && oldGamePadState.Buttons.B == ButtonState.Released)
            {
                // Handle A button press
                highway.SetFretPressed(1, true);
            }
            if (currentGamePadState.Buttons.B == ButtonState.Released)
            {
                highway.SetFretPressed(1, false);
            }

            //YELLOW
            if (currentGamePadState.Buttons.Y == ButtonState.Pressed && oldGamePadState.Buttons.Y == ButtonState.Released)
            {
                // Handle A button press
                highway.SetFretPressed(2, true);
            }
            if (currentGamePadState.Buttons.Y == ButtonState.Released)
            {
                highway.SetFretPressed(2, false);
            }
            //BLUE
            if (currentGamePadState.Buttons.X == ButtonState.Pressed && oldGamePadState.Buttons.X == ButtonState.Released)
            {
                // Handle A button press
                highway.SetFretPressed(3, true);
            }
            if (currentGamePadState.Buttons.X == ButtonState.Released)
            {
                highway.SetFretPressed(3, false);
            }
            //ORANGE
            if (currentGamePadState.Buttons.LeftShoulder == ButtonState.Pressed && oldGamePadState.Buttons.LeftShoulder == ButtonState.Released)
            {
                // Handle A button press
                highway.SetFretPressed(4, true);
            }
            if (currentGamePadState.Buttons.LeftShoulder == ButtonState.Released)
            {
                highway.SetFretPressed(4, false);
            }


            songTimeMs = songClock.Elapsed.TotalMilliseconds;

            highway.Update(gameTime);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Blue);

            // TODO: Add your drawing code here
            
            _spriteBatch.Begin();

            _spriteBatch.Draw(ghScreenshot, window, Color.White);



            //for (int i = 0; i < testNotes.Count; i++)
            //{
            //    Rectangle destination = new Rectangle(100 + (i * 150), 300, 120, 80);

            //    noteRenderer.Draw(_spriteBatch, testNotes[i], destination);
            //}









            float strikeY = GraphicsDevice.Viewport.Height * 0.885f;

            foreach (ChartNote note in activeNotes)
            {
                float noteY = strikeY -
                    (float)((note.TimeMs - songTimeMs) / 1000.0)
                    * noteScrollSpeed;

                // Don't draw notes outside the visible highway.
                if (noteY < 100 || noteY > GraphicsDevice.Viewport.Height)
                    continue;

                Vector2 position = highway.GetLaneCenter(
                    note.Fret,
                    noteY
                );

                noteRenderer.Draw(
                    _spriteBatch,
                    note,
                    position,
                    45f,
                    30f
                );
            }
            _spriteBatch.End();
            highway.Draw(_spriteBatch);


            base.Draw(gameTime);
        }
    }
}
                                                                               
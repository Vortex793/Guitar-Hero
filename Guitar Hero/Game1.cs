using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Media;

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

        private Song currentSong;

        private SongManager songManager;


        private bool[] fretHeld = new bool[5];


        private const double HitWindowMs = 100.0;

        private KeyboardState currentKeyboardState;
        private KeyboardState oldKeyboardState;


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


            currentSong = Content.Load<Song>("Songs/MTAF/mtafBackingTrack");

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

            oldKeyboardState = currentKeyboardState;
            currentKeyboardState = Keyboard.GetState();


            fretHeld[0] = currentGamePadState.Buttons.A == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.D1); ;
            fretHeld[1] = currentGamePadState.Buttons.B == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.D2); ;
            fretHeld[2] = currentGamePadState.Buttons.Y == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.D3); ;
            fretHeld[3] = currentGamePadState.Buttons.X == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.D4); ;
            fretHeld[4] = currentGamePadState.Buttons.LeftShoulder == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.D5); ;

            for (int i = 0; i < 5; i++)
            {
                highway.SetFretPressed(i, fretHeld[i]);
            }

            // 4. Strum check (Single press ONLY, using oldKeyboardState)
            bool strumPressed = currentKeyboardState.IsKeyDown(Keys.Space) && oldKeyboardState.IsKeyUp(Keys.Space);
            if (strumPressed)
            {
                TryHitNote();
            }

            songTimeMs = songClock.Elapsed.TotalMilliseconds;
            
            UpdateMissedNotes();
            highway.Update(gameTime);
            base.Update(gameTime);


            //if (currentKeyboardState.IsKeyDown(Keys.D1) && oldKeyboardState.IsKeyUp(Keys.D1))
            //{
            //    highway.SetFretPressed(0, true);
            //}
            //else
            //{
            //    fretHeld[0] = false;
            //}
            ////GREEN
            //if (currentGamePadState.Buttons.A == ButtonState.Pressed && oldGamePadState.Buttons.A == ButtonState.Released)
            //{
            //    // Handle A button press
            //    highway.SetFretPressed(0, true);
            //}
            //if (currentGamePadState.Buttons.A == ButtonState.Released)
            //{
            //    highway.SetFretPressed(0, false);
            //}

            ////RED
            //if (currentGamePadState.Buttons.B == ButtonState.Pressed && oldGamePadState.Buttons.B == ButtonState.Released)
            //{
            //    // Handle A button press
            //    highway.SetFretPressed(1, true);
            //}
            //if (currentGamePadState.Buttons.B == ButtonState.Released)
            //{
            //    highway.SetFretPressed(1, false);
            //}

            ////YELLOW
            //if (currentGamePadState.Buttons.Y == ButtonState.Pressed && oldGamePadState.Buttons.Y == ButtonState.Released)
            //{
            //    // Handle A button press
            //    highway.SetFretPressed(2, true);
            //}
            //if (currentGamePadState.Buttons.Y == ButtonState.Released)
            //{
            //    highway.SetFretPressed(2, false);
            //}
            ////BLUE
            //if (currentGamePadState.Buttons.X == ButtonState.Pressed && oldGamePadState.Buttons.X == ButtonState.Released)
            //{
            //    // Handle A button press
            //    highway.SetFretPressed(3, true);
            //}
            //if (currentGamePadState.Buttons.X == ButtonState.Released)
            //{
            //    highway.SetFretPressed(3, false);
            //}
            ////ORANGE
            //if (currentGamePadState.Buttons.LeftShoulder == ButtonState.Pressed && oldGamePadState.Buttons.LeftShoulder == ButtonState.Released)
            //{
            //    // Handle A button press
            //    highway.SetFretPressed(4, true);
            //}
            //if (currentGamePadState.Buttons.LeftShoulder == ButtonState.Released)
            //{
            //    highway.SetFretPressed(4, false);
            //}

            //oldKeyboardState = currentKeyboardState;
            //currentKeyboardState = Keyboard.GetState();
            //bool strumPressed = currentKeyboardState.IsKeyDown(Keys.Space) && oldKeyboardState.IsKeyUp(Keys.Space);
            //if (strumPressed)
            //{
            //    TryHitNote();
            //}
            //songTimeMs = songClock.Elapsed.TotalMilliseconds;

            //highway.Update(gameTime);
            //base.Update(gameTime);
        }
        private void TryHitNote()
        {
            ChartNote closestNote = null;
            double smallestDifference = double.MaxValue;

            foreach (ChartNote note in activeNotes)
            {
                if (note.IsHit || note.IsMissed)
                    continue;

                // Check whether the note is close enough to its hit time.
                double difference = Math.Abs(note.TimeMs - songTimeMs);

                if (difference > HitWindowMs)
                    continue;

                // Check whether the correct fret is being held.
                if (!fretHeld[note.Fret])
                    continue;

                // Find the closest eligible note.
                if (difference < smallestDifference)
                {
                    smallestDifference = difference;
                    closestNote = note;
                }
            }

            if (closestNote != null)
            {
                closestNote.IsHit = true;

                Debug.WriteLine(
                    $"HIT! Fret: {closestNote.Fret}, " +
                    $"Timing error: {closestNote.TimeMs - songTimeMs} ms"
                );

                highway.SetFretHit(closestNote.Fret);
            }
        }
        private void UpdateMissedNotes()
        {
            foreach (ChartNote note in activeNotes)
            {
                if (note.IsHit || note.IsMissed)
                    continue;

                if (songTimeMs > note.TimeMs + HitWindowMs)
                {
                    note.IsMissed = true;

                    Debug.WriteLine(
                        $"MISSED! Fret: {note.Fret}"
                    );
                }
            }
        }
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Blue);

            // Draw the background screenshot.
            _spriteBatch.Begin();
            _spriteBatch.Draw(ghScreenshot, window, Color.White);
            _spriteBatch.End();

            // Draw the highway and fret buttons.
            highway.Draw(_spriteBatch);

            // Draw notes ON TOP of the highway.
            _spriteBatch.Begin();

            float strikeY = GraphicsDevice.Viewport.Height * 0.885f;

            foreach (ChartNote note in activeNotes)
            {
                float noteY = strikeY -
                    (float)((note.TimeMs - songTimeMs) / 1000.0)
                    * noteScrollSpeed;

                // Only draw notes within the highway's vertical range.
                float highwayTop = GraphicsDevice.Viewport.Height * 0.43f;

                if (noteY < highwayTop || noteY > GraphicsDevice.Viewport.Height)
                    continue;

                Vector2 position = highway.GetLaneCenter(
                    note.Fret,
                    noteY
                );

                // Calculate how far the note is down the highway.
                float amount = (noteY - highwayTop) /
                               (strikeY - highwayTop);

                // Keep the scale between 0 and 1.
                amount = MathHelper.Clamp(amount, 0f, 1f);

                // Notes are smaller near the top and larger near the bottom.
                float scale = MathHelper.Lerp(0.65f, 1.25f, amount);

                float laneWidth = highway.GetLaneWidth(noteY);

                float noteWidth = laneWidth * 0.80f;
                float noteHeight = noteWidth * 0.65f;

                noteRenderer.Draw(
                    _spriteBatch,
                    note,
                    position,
                    noteWidth,
                    noteHeight
                );
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
                                                                               
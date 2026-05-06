using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Net.Http.Headers;

namespace Monogame_1._3__Part_2____Mouse_Clicks
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;

        Texture2D quit;
        Texture2D wand;

        Rectangle quitRect;
        Rectangle wandRect;

        MouseState mouseState;
        MouseState previousMouseState;

        Color button = Color.Yellow;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 500);

            quitRect = new Rectangle(10, 10, 200, 80);
            
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            quit = Content.Load<Texture2D>("QuitButton");
            wand = Content.Load<Texture2D>("wand");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            button = Color.Yellow;

            previousMouseState = mouseState;
            mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                if(quitRect.Contains(mouseState.Position))
                Exit();
            }

            if (quitRect.Contains(mouseState.Position))
            {
                button = Color.LightBlue;
            }

            wandRect = new Rectangle(mouseState.X, mouseState.Y, 50, 50);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();
            _spriteBatch.Draw(quit, quitRect, button);
            _spriteBatch.Draw(wand, wandRect, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

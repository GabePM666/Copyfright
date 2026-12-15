using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Copyfright
{
    public class Game1 : Game
    {
        private readonly GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D pixel;
        private SpriteFont font;
        private readonly GameState state = new GameState();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Copyfright";
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = Tuning.WindowWidth;
            graphics.PreferredBackBufferHeight = Tuning.WindowHeight;
            graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
            font = Content.Load<SpriteFont>("Font");
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            KeyboardState keyboard = Keyboard.GetState();
            float moveInput = 0f;
            if (keyboard.IsKeyDown(Keys.Left))
                moveInput -= 1f;
            if (keyboard.IsKeyDown(Keys.Right))
                moveInput += 1f;

            state.Update(dt, moveInput, keyboard.IsKeyDown(Keys.Space), keyboard.IsKeyDown(Keys.R));

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(24, 28, 48));

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(pixel, new Rectangle(0, (int)Tuning.FloorY, Tuning.WindowWidth, Tuning.WindowHeight - (int)Tuning.FloorY), new Color(60, 66, 90));
            spriteBatch.Draw(pixel, state.Door.Bounds, Color.ForestGreen);
            spriteBatch.Draw(pixel, state.Player.Bounds, Color.Gold);
            spriteBatch.Draw(pixel, state.Guard.Bounds, Color.Crimson);

            if (state.Status == GameStatus.Won)
                spriteBatch.DrawString(font, "PUBLIC DOMAIN! YOU ARE FREE", new Vector2(Tuning.MessageX, Tuning.MessageY), Color.White);
            else if (state.Status == GameStatus.Lost)
                spriteBatch.DrawString(font, "COPYRIGHT STRIKE! PRESS R", new Vector2(Tuning.MessageX, Tuning.MessageY), Color.White);
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

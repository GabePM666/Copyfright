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
        private Texture2D playerTexture;
        private Texture2D guardTexture;
        private Texture2D doorTexture;
        private Texture2D heartTexture;
        private Texture2D backgroundTexture;
        private bool playerFacingLeft;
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
            playerTexture = Content.Load<Texture2D>(Tuning.PlayerTexture);
            guardTexture = Content.Load<Texture2D>(Tuning.GuardTexture);
            doorTexture = Content.Load<Texture2D>(Tuning.DoorTexture);
            heartTexture = Content.Load<Texture2D>(Tuning.HeartTexture);
            backgroundTexture = Content.Load<Texture2D>(Tuning.BackgroundTexture);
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

            if (state.Player.Velocity.X < 0f)
                playerFacingLeft = true;
            else if (state.Player.Velocity.X > 0f)
                playerFacingLeft = false;

            SpriteEffects playerEffects = playerFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects guardEffects = state.Guard.Direction < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(backgroundTexture, new Rectangle(0, 0, Tuning.WindowWidth, Tuning.WindowHeight), Color.White);
            spriteBatch.Draw(pixel, new Rectangle(0, (int)Tuning.FloorY, Tuning.WindowWidth, Tuning.WindowHeight - (int)Tuning.FloorY), new Color(60, 66, 90));
            spriteBatch.Draw(doorTexture, SpriteRect(state.Door.Bounds, Tuning.DoorDrawWidth, Tuning.DoorDrawHeight), Color.White);
            spriteBatch.Draw(playerTexture, SpriteRect(state.Player.Bounds, Tuning.PlayerDrawWidth, Tuning.PlayerDrawHeight), null, Color.White, 0f, Vector2.Zero, playerEffects, 0f);
            spriteBatch.Draw(guardTexture, SpriteRect(state.Guard.Bounds, Tuning.GuardDrawWidth, Tuning.GuardDrawHeight), null, Color.White, 0f, Vector2.Zero, guardEffects, 0f);
            for (int i = 0; i < state.Lives; i++)
                spriteBatch.Draw(heartTexture, new Rectangle(Tuning.HeartMargin + i * (Tuning.HeartSize + Tuning.HeartMargin), Tuning.HeartMargin, Tuning.HeartSize, Tuning.HeartSize), Color.White);

            string message = null;
            if (state.Status == GameStatus.Won)
                message = "PUBLIC DOMAIN! YOU ARE FREE";
            else if (state.Status == GameStatus.Lost)
                message = "COPYRIGHT STRIKE! PRESS R";

            if (message != null)
            {
                Vector2 messagePosition = new Vector2(Tuning.MessageX, Tuning.MessageY);
                spriteBatch.DrawString(font, message, messagePosition + Vector2.One, Color.Black);
                spriteBatch.DrawString(font, message, messagePosition, Color.White);
            }
            spriteBatch.End();

            base.Draw(gameTime);
        }

        private static Rectangle SpriteRect(Rectangle bounds, int width, int height)
        {
            return new Rectangle(bounds.Center.X - width / 2, bounds.Bottom - height, width, height);
        }
    }
}

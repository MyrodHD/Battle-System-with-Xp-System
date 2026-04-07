using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Battle_System_with_Xp_System
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        BattleSystem _battleSystem;
        Player _player;
        SpriteFont _font;

        Screen screen;

        public enum Screen
        {
            Main,
            Battle,
            Victory,
        }

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        private KeyboardState previousState;
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            _battleSystem = new BattleSystem();

            screen = Screen.Main;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _font = Content.Load<SpriteFont>("File");

            _player = new Player("Hero", 100, 10);

            _battleSystem.StartBattle(_player);

        }

        protected override void Update(GameTime gameTime)
        {

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            _battleSystem.Update(gameTime);

            var kstate = Keyboard.GetState();


            if (kstate.IsKeyDown(Keys.Enter))
            {
                screen = Screen.Battle;
            }

            if (screen == Screen.Battle)
            {
                if (_battleSystem.State == BattleState.PlayerTurn)
                {
                    if (kstate.IsKeyDown(Keys.Z) && previousState.IsKeyUp(Keys.Z)) 
                        _battleSystem.OnAttack();

                    if (kstate.IsKeyDown(Keys.X) && previousState.IsKeyUp(Keys.X)) 
                        _battleSystem.OnHeal();
                }

                else if (_battleSystem.State == BattleState.Won || _battleSystem.State == BattleState.Lost)
                {
                    if (kstate.IsKeyDown(Keys.Space))
                    {
                        _battleSystem.StartNextBattle();
                    }

                }
            }

            previousState = kstate;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            Enemy enemy = _battleSystem._enemy;

            _spriteBatch.Begin();
            
            if (screen == Screen.Battle)
            {
                _spriteBatch.DrawString(_font, "--- BATTLE LOG ---", new Vector2(50, 50), Color.Gold);
                _spriteBatch.DrawString(_font, _battleSystem.BattleText, new Vector2(50, 80), Color.White);

                _spriteBatch.DrawString(_font, "--- PLAYER ---", new Vector2(50, 200), Color.Lime);
                _spriteBatch.DrawString(_font, $"Name: {_player.Name}", new Vector2(50, 220), Color.White);
                _spriteBatch.DrawString(_font, $"HP:   {_player.CurrentHP} / {_player.MaxHP}", new Vector2(50, 240), Color.White);
                _spriteBatch.DrawString(_font, $"LVL:  {_player.Level} (XP: {_player.CurrentXP}/{_player.XPToNextLevel})", new Vector2(50, 260), Color.White);

                _spriteBatch.DrawString(_font, "--- ENEMY ---", new Vector2(400, 200), Color.Red);
                _spriteBatch.DrawString(_font, $"Name: {enemy.Name}", new Vector2(400, 220), Color.White);
                _spriteBatch.DrawString(_font, $"HP:   {enemy.CurrentHP} / {enemy.MaxHP}", new Vector2(400, 240), Color.White);
                _spriteBatch.DrawString(_font, "CONTROLS: [Z] Attack   [X] Heal", new Vector2(50, 400), Color.Gray);

                _spriteBatch.DrawString(_font, $"DEBUG STATE: {_battleSystem.State}", new Vector2(400, 50), Color.Red);
                _spriteBatch.DrawString(_font, $"TIMER: {_battleSystem._waitTimer}", new Vector2(400, 70), Color.Red);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Threading.Tasks;

namespace Battle_System_with_Xp_System
{

    public enum BattleState
    {
        Start,
        PlayerTurn,
        EnemyTurn,
        Won,
        Lost
    }

    internal class BattleSystem
    {
        public BattleState State;
        public string BattleText = "Ready...";

        private Player _player;
        public Enemy _enemy;

        private Random _rng = new Random();

        public float _waitTimer = 0f;
        private const float TURN_DELAY = 1.5f;

        public void StartBattle(Player player)
        {
            _player = player;
            State = BattleState.PlayerTurn; // Immediate start
            SpawnNewEmeny();
            BattleText = $"A wild {_enemy.Name} appeared!";
        }

        public void Update(GameTime gameTime)
        {
            
                _waitTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            

            if (_waitTimer <= 0)
            {
                EnemyTurnLogic();

                _waitTimer = 100f;
            }
        }

        public void OnAttack()
        {
            if (State != BattleState.PlayerTurn) return;

            int dmg = GetRandomDamage(_player.AttackPower);

            bool enemyDied = _enemy.TakeDamage(dmg);

            BattleText = $"You hit {_enemy.Name} for {_player.AttackPower} damage.";

            if (enemyDied)
            {
                State = BattleState.Won;
            }
            else
            {
                State = BattleState.EnemyTurn;
                _waitTimer = 1.5f;
            }
        }

        public void OnHeal()
        {
            if (State != BattleState.PlayerTurn) return;

            int healAmount = _rng.Next(8,15);
              
            _player.Heal(healAmount);
            BattleText = "You healed 10 HP.";

            State = BattleState.EnemyTurn;
            _waitTimer = TURN_DELAY;
        }

        private void EnemyTurnLogic()
        {
            int dmg = GetRandomDamage(_enemy.AttackPower);

            bool playerDied = _player.TakeDamage(dmg);

            if (playerDied)
            {
                State = BattleState.Lost;
            }
            else
            {
                State = BattleState.PlayerTurn;
                _waitTimer = 1.5f;
            }

                BattleText += $"\n{_enemy.Name} hit you for {_enemy.AttackPower}!";
        }

        private int GetRandomDamage(int basePower)
        {
            //Creates a range from (Power - 2) to (Power + 2)
            // +3 is because the upper bound of Next() is exclusive
            int min = basePower - 2;
            int max = basePower + 3;

            //Prevents Negative Damage if power is low
            if (min < 0)
                min = 0;

            return _rng.Next(min,max);
        }

        private void EndBattle(bool won)
        {
            if (won)
            {
                State = BattleState.Won;
                bool leveled = _player.GainXP(_enemy.XPReward);
                BattleText += $"\nVictory! +{_enemy.XPReward} XP.";
                if (leveled) BattleText += " LEVEL UP!";
            }
            else
            {
                State = BattleState.Lost;
                BattleText += "\nDEFEAT. Game Over.";
            }

        }

        public void SpawnNewEmeny()
        {
            int levelScale = _player.Level + 2;

            _enemy = new Enemy(
                    "Slime",
                    30 + levelScale,
                    2 + (_player.Level * 1),
                    50 + levelScale
            );

            State = BattleState.PlayerTurn;
        }

        public void StartNextBattle()
        {

            if (State == BattleState.Won || State == BattleState.Lost)
            {

                if (State == BattleState.Lost)
                {
                    _player.Heal(_player.MaxHP);
                }

                SpawnNewEmeny();
            }
        }

    }
}

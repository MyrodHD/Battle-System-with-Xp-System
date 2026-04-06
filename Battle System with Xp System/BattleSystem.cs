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
        private Enemy _enemy;

        public void StartBattle(Player player, Enemy enemy)
        {
            _player = player;
            _enemy = enemy;
            State = BattleState.PlayerTurn; // Immediate start
            BattleText = $"A wild {_enemy.Name} appeared!";
        }

        public void OnAttack()
        {
            if (State != BattleState.PlayerTurn) return;

            bool enemyDied = _enemy.TakeDamage(_player.AttackPower);
            BattleText = $"You hit {_enemy.Name} for {_player.AttackPower} damage.";

            if (enemyDied) EndBattle(true);
            else
            {
                State = BattleState.EnemyTurn;
                EnemyTurnLogic();
            }
        }

        public void OnHeal()
        {
            if (State != BattleState.PlayerTurn) return;

            _player.Heal(10);
            BattleText = "You healed 10 HP.";

            State = BattleState.EnemyTurn;
            EnemyTurnLogic();
        }

        private void EnemyTurnLogic()
        {
            // Immediate counter-attack for logic simplicity
            bool playerDied = _player.TakeDamage(_enemy.AttackPower);
            BattleText += $"\n{_enemy.Name} hit you for {_enemy.AttackPower}!";

            if (playerDied) EndBattle(false);
            else State = BattleState.PlayerTurn;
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
                BattleText += "\nDEFEAT.";
            }

        }

    }
}
